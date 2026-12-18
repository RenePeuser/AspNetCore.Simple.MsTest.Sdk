using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Argument.Check;
using Microsoft.AspNetCore.StaticFiles;

namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>A context that may carry a multipart body (the http assert context and its response copy).</summary>
    internal interface IMultipartFormCarrier
    {
        MultipartForm? MultipartForm { get; }
    }

    /// <summary>One part of a multipart/form-data body.</summary>
    internal sealed record MultipartPart(string Name,
                                         byte[] Content,
                                         string ContentType,
                                         string? FileName)
    {
        public bool IsFile => FileName is not null;
    }

    /// <summary>
    /// The multipart/form-data body of a fluent chain. Immutable and fully materialized (every file already read
    /// into bytes) - a chain can be stored, branched and executed more than once.
    /// </summary>
    internal sealed record MultipartForm(ImmutableList<MultipartPart> Parts)
    {
        private static readonly FileExtensionContentTypeProvider ContentTypes = new();

        /// <summary>A fresh content per call - HttpClient disposes the content it sent.</summary>
        public MultipartFormDataContent ToHttpContent()
        {
            var content = new MultipartFormDataContent();

            foreach (var part in Parts)
            {
                // owned and disposed by the multipart content
#pragma warning disable CA2000
                var partContent = new ByteArrayContent(part.Content);
#pragma warning restore CA2000
                partContent.Headers.ContentType = MediaTypeHeaderValue.Parse(part.ContentType);

                if (part.IsFile)
                {
                    content.Add(partContent, part.Name, part.FileName!);
                }
                else
                {
                    content.Add(partContent, part.Name);
                }
            }

            return content;
        }

        /// <summary>
        /// The parts as curl <c>--form</c> arguments. A file shows as <c>@name</c> - curl reads it from disk, so the
        /// command runs once the file lies next to it; the text parts are complete.
        /// </summary>
        public IEnumerable<string> ToCurlArguments()
        {
            foreach (var part in Parts)
            {
                if (part.IsFile)
                {
                    yield return $"--form '{part.Name}=@{part.FileName};type={part.ContentType}'";
                }
                else if (part.ContentType.StartsWith("text/plain", StringComparison.OrdinalIgnoreCase))
                {
                    yield return $"--form '{part.Name}={Encoding.UTF8.GetString(part.Content)}'";
                }
                else
                {
                    yield return $"--form '{part.Name}={Encoding.UTF8.GetString(part.Content)};type={part.ContentType}'";
                }
            }
        }

        /// <summary>A short, single line, human readable form of the body for failure output.</summary>
        public string Describe()
        {
            return string.Join("; ",
                               Parts.Select(part => part.IsFile
                                                        ? $"{part.Name}: file '{part.FileName}' ({part.ContentType}, {part.Content.Length} bytes)"
                                                        : $"{part.Name}: {Encoding.UTF8.GetString(part.Content)}"));
        }

        internal static string ContentTypeFor(string fileName)
        {
            return ContentTypes.TryGetContentType(fileName, out var contentType) ? contentType : "application/octet-stream";
        }
    }

    /// <summary>The <see cref="IMultipartFormConfiguring"/> a chain's AcceptsMultipart hands to the caller's lambda.</summary>
    internal sealed class MultipartFormBuilder(Assembly callingAssembly,
                                               JsonSerializerOptions jsonSerializerOptions) : IMultipartFormConfiguring
    {
        private readonly List<MultipartPart> _parts = [];

        public IMultipartFormConfiguring WithField(string name,
                                                   string value)
        {
            Throw.IfNullOrWhiteSpace(name);
            Throw.IfNull(value);

            _parts.Add(new MultipartPart(name, Encoding.UTF8.GetBytes(value), "text/plain; charset=utf-8", null));

            return this;
        }

        public IMultipartFormConfiguring WithJson<T>(string name,
                                                     T value)
        {
            Throw.IfNullOrWhiteSpace(name);

            _parts.Add(new MultipartPart(name, JsonSerializer.SerializeToUtf8Bytes(value, jsonSerializerOptions), "application/json; charset=utf-8", null));

            return this;
        }

        public IMultipartFormConfiguring WithFile(string name,
                                                  byte[] content,
                                                  string fileName,
                                                  string? contentType = null)
        {
            Throw.IfNullOrWhiteSpace(name);
            Throw.IfNull(content);
            Throw.IfNullOrWhiteSpace(fileName);

            _parts.Add(new MultipartPart(name, content.ToArray(), contentType ?? MultipartForm.ContentTypeFor(fileName), fileName));

            return this;
        }

        public IMultipartFormConfiguring WithFile(string name,
                                                  Stream content,
                                                  string fileName,
                                                  string? contentType = null)
        {
            Throw.IfNull(content);

            using var buffer = new MemoryStream();
            content.CopyTo(buffer);

            return WithFile(name, buffer.ToArray(), fileName, contentType);
        }

        public IMultipartFormConfiguring WithEmbeddedFile(string name,
                                                          string embeddedFileName,
                                                          string? contentType = null)
        {
            Throw.IfNullOrWhiteSpace(embeddedFileName);

            var resourceName = FindResource(embeddedFileName);

            using var stream = callingAssembly.GetManifestResourceStream(resourceName)
                               ?? throw new InvalidOperationException($"The embedded file '{resourceName}' could not be opened.");

            var fileName = Path.GetFileName(embeddedFileName.Replace('/', '.').Replace('\\', '.'));
            fileName = FileNameOf(fileName);

            return WithFile(name, stream, fileName, contentType);
        }

        public MultipartForm Build()
        {
            if (_parts.Count == 0)
            {
                throw new ArgumentException("AcceptsMultipart needs at least one part - an empty form is no body. Without a body: go to Produces… directly.");
            }

            return new MultipartForm(_parts.ToImmutableList());
        }

        /// <summary>
        /// Exactly one manifest resource has to end with the name - a substring match would bind "Contract.pdf" to
        /// "OldContract.pdf" and upload the wrong file without anybody noticing.
        /// </summary>
        private string FindResource(string embeddedFileName)
        {
            var dotted = embeddedFileName.Replace('/', '.').Replace('\\', '.');

            var matches = callingAssembly.GetManifestResourceNames()
                                         .Where(resource => resource.Equals(dotted, StringComparison.OrdinalIgnoreCase) ||
                                                            resource.EndsWith("." + dotted, StringComparison.OrdinalIgnoreCase))
                                         .ToList();

            return matches.Count switch
            {
                1 => matches[0],
                0 => throw new ArgumentException($"No embedded file '{embeddedFileName}' in {callingAssembly.GetName().Name}. Add it as <EmbeddedResource Include=\"…\\{embeddedFileName}\" /> to the test project.", nameof(embeddedFileName)),
                _ => throw new ArgumentException($"'{embeddedFileName}' names more than one embedded file: {string.Join(", ", matches)}. Use the dotted path (\"Folder.{embeddedFileName}\") to pick one.", nameof(embeddedFileName))
            };
        }

        // "Uploads.Contract.pdf" -> "Contract.pdf": the last two dot segments are name and extension
        private static string FileNameOf(string dottedName)
        {
            var segments = dottedName.Split('.');

            return segments.Length <= 2 ? dottedName : string.Join('.', segments[^2], segments[^1]);
        }
    }
}