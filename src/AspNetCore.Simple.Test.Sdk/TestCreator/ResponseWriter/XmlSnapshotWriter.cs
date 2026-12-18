using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Extensions.Pack;

namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>
    /// Records an *.xml snapshot: the file holds exactly the XML the api wrote (the body only - status stays with
    /// <c>Produces(...)</c>), indented, with a parameter's value written back as its <c>$Placeholder$</c>.
    /// A snapshot that already says the same (XML wise - formatting and placeholders are left alone) is not touched.
    /// </summary>
    internal static class XmlSnapshotWriter
    {
        /// <returns><c>true</c> when the file was written.</returns>
        public static bool Write(FileInfo? targetFile,
                                 string actualXml,
                                 (string Key, object? Value)[] parameters,
                                 Func<string, string> resolveParameters)
        {
            if (targetFile.IsNull() || actualXml.IsNullOrWhiteSpace())
            {
                return false;
            }

            var actual = XDocument.Parse(actualXml);
            StripUnusedNamespaceDeclarations(actual);

            if (targetFile.Exists && SameXml(File.ReadAllText(targetFile.FullName), actual, resolveParameters))
            {
                return false;
            }

            ReplaceWithPlaceholders(actual, parameters);

            if (targetFile.Directory is { Exists: false })
            {
                targetFile.Directory.Create();
            }

            var settings = new XmlWriterSettings
            {
                Indent = true,
                OmitXmlDeclaration = true,
                NewLineHandling = NewLineHandling.Replace,

                // The writer is created over a StreamWriter - without this the file stays locked.
                CloseOutput = true
            };

            // UTF-8 without a byte order mark: the file is read back as text and committed as it is.
            using (var writer = XmlWriter.Create(new StreamWriter(targetFile.FullName, false, new System.Text.UTF8Encoding(false)), settings))
            {
                actual.Save(writer);
            }

            return true;
        }

        private static bool SameXml(string existing,
                                    XDocument actual,
                                    Func<string, string> resolveParameters)
        {
            try
            {
                var expected = XDocument.Parse(resolveParameters(existing));
                StripUnusedNamespaceDeclarations(expected);

                return XNode.DeepEquals(expected.Root!, actual.Root!);
            }
            catch (XmlException)
            {
                // A file somebody is in the middle of editing is replaced by what the api answers.
                return false;
            }
        }

        /// <summary>
        /// XmlSerializer writes xmlns:xsi and xmlns:xsd on every root, used or not. A snapshot a person writes by hand
        /// does not have them, and they say nothing - so they are neither recorded nor compared.
        /// </summary>
        private static void StripUnusedNamespaceDeclarations(XDocument document)
        {
            foreach (var element in document.Descendants().ToList())
            {
                foreach (var declaration in element.Attributes().Where(attribute => attribute.IsNamespaceDeclaration).ToList())
                {
                    var ns = XNamespace.Get(declaration.Value);
                    var used = element.DescendantsAndSelf().Any(node => node.Name.Namespace == ns ||
                                                                       node.Attributes().Any(attribute => attribute.IsNamespaceDeclaration.IsFalse() &&
                                                                                                          attribute.Name.Namespace == ns));

                    if (used.IsFalse())
                    {
                        declaration.Remove();
                    }
                }
            }
        }

        internal static void ReplaceWithPlaceholders(XDocument document,
                                                    (string Key, object? Value)[] parameters)
        {
            var values = parameters.Where(parameter => parameter.Key.IsNotNullOrWhiteSpace() && parameter.Value.IsNotNull())
                                   .Select(parameter => (Placeholder: $"${parameter.Key.Trim('$')}$",
                                                         Text: Convert.ToString(parameter.Value, CultureInfo.InvariantCulture) ?? string.Empty))
                                   .Where(parameter => parameter.Text.Length > 0)
                                   .ToList();

            if (values.Count == 0)
            {
                return;
            }

            foreach (var element in document.Descendants())
            {
                foreach (var attribute in element.Attributes().Where(attribute => attribute.IsNamespaceDeclaration.IsFalse()))
                {
                    var match = values.FirstOrDefault(value => value.Text == attribute.Value);

                    if (match.Placeholder.IsNotNull())
                    {
                        attribute.Value = match.Placeholder;
                    }
                }

                // Only a leaf element: <Id>5</Id>. A parent's text is its children.
                if (element.HasElements.IsFalse() && element.FirstNode is XText)
                {
                    var match = values.FirstOrDefault(value => value.Text == element.Value);

                    if (match.Placeholder.IsNotNull())
                    {
                        element.Value = match.Placeholder;
                    }
                }
            }
        }
    }
}