using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>
    /// The last gate every failure passes before it is thrown: it makes sure the message honours the
    /// <see cref="OutputMode"/>. Failures that were already rendered for the mode (the api asserts, the value
    /// asserts) pass untouched. Everything written freehand - the error handlers, the endpoint validation, the
    /// usage errors - follows the one layout (banner, titled sections, <c>Key : Value</c> lines), so it is turned
    /// into the structured json from that layout instead of every writer knowing the mode.
    /// </summary>
    internal static partial class FailureOutputConverter
    {
        internal const string HybridMarker = "===== AI OUTPUT (JSON) =====";

        /// <summary>Converts the message for the mode currently configured. Without a provider nothing is known - unchanged.</summary>
        internal static string Apply(string message)
        {
            var mode = HttpClientAssertExtensions.TryGetService<IOutputModeService>()?.GetOutputMode() ?? OutputMode.Human;

            return Convert(message, mode);
        }

        internal static string Convert(string message,
                                       OutputMode mode)
        {
            if (mode == OutputMode.Human || IsRendered(message))
            {
                return message;
            }

            var json = ToJson(message);

            return mode == OutputMode.Ai
                       ? json
                       : $"{message}\n{new string('=', 80)}\n{HybridMarker}\n{new string('=', 80)}\n\n{json}";
        }

        // Already json (Ai) or already carrying the json part (Hybrid).
        private static bool IsRendered(string message)
        {
            var trimmed = message.TrimStart();

            return trimmed.StartsWith('{') || message.Contains(HybridMarker, StringComparison.Ordinal);
        }

        internal static string ToJson(string message)
        {
            var lines = AnsiEscape().Replace(message, string.Empty)
                                    .Split('\n')
                                    .Select(l => l.TrimEnd('\r').TrimEnd())
                                    .ToList();

            var title = string.Empty;
            var sections = new List<Section>();
            Section? current = null;

            for (var i = 0; i < lines.Count; i++)
            {
                var line = lines[i];

                if (IsBanner(line))
                {
                    // ═══ / title / ═══ - the first one carries the title, any later one only closes.
                    if (title.Length == 0 && i + 2 < lines.Count && IsBanner(lines[i + 2]) && !IsBanner(lines[i + 1]))
                    {
                        title = StripSymbol(lines[i + 1]);
                        i += 2;
                    }
                    else
                    {
                        current = null;
                    }

                    continue;
                }

                if (i + 1 < lines.Count && IsSeparator(lines[i + 1]) && line.Trim().Length > 0)
                {
                    current = new Section(StripSymbol(line));
                    sections.Add(current);
                    i++;

                    continue;
                }

                if (line.Trim().Length == 0)
                {
                    continue;
                }

                if (current is null)
                {
                    current = new Section(string.Empty);
                    sections.Add(current);
                }

                current.Lines.Add(line.Trim());
            }

            var fields = sections.FirstOrDefault(s => s.Title.Equals("Test Information", StringComparison.OrdinalIgnoreCase))?.Fields();

            string? Field(string key)
            {
                return fields is not null && fields.TryGetValue(key, out var value) ? value : null;
            }

            var output = new
            {
                errorCode = title.Length == 0 ? "ASSERTION_FAILED" : NonCodeChars().Replace(title.ToUpperInvariant(), "_").Trim('_'),
                severity = "error",
                title = title.Length == 0 ? null : title,
                project = Field("Project"),
                @class = Field("Class"),
                method = Field("Method"),
                file = Field("File"),
                line = Field("Line"),
                message = title.Length == 0 && sections.Count == 1 && sections[0].Title.Length == 0 ? string.Join("\n", sections[0].Lines) : null,
                sections = title.Length == 0 && sections.Count == 1 && sections[0].Title.Length == 0
                               ? null
                               : sections.Select(s => new { title = s.Title.Length == 0 ? null : s.Title, fields = s.Fields(), lines = s.Lines })
            };

            return JsonConvert.SerializeObject(output, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        }

        private static bool IsBanner(string line)
        {
            var t = line.Trim();

            return t.Length >= 10 && t.All(c => c == '═');
        }

        private static bool IsSeparator(string line)
        {
            var t = line.Trim();

            return t.Length >= 10 && t.All(c => c == '─');
        }

        // "📦 Test Information" -> "Test Information": the symbol is decoration, the words are the content.
        private static string StripSymbol(string line)
        {
            var text = line.Trim();
            var start = 0;

            while (start < text.Length && !char.IsLetterOrDigit(text[start]) && text[start] != '[' && text[start] != '{')
            {
                start++;
            }

            return text[start..].Trim();
        }

        [GeneratedRegex("\u001b\\[[0-9;]*m")]
        private static partial Regex AnsiEscape();

        [GeneratedRegex("[^A-Z0-9]+")]
        private static partial Regex NonCodeChars();

        [GeneratedRegex(@"^([A-Za-z][A-Za-z0-9 ./-]{0,30}?)\s*:\s+(\S.*)$")]
        private static partial Regex KeyValue();

        private sealed class Section(string title)
        {
            public string Title { get; } = title;

            public List<string> Lines { get; } = [];

            public Dictionary<string, string> Fields()
            {
                var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                foreach (var match in Lines.Select(l => KeyValue().Match(l)).Where(m => m.Success))
                {
                    fields.TryAdd(match.Groups[1].Value.Trim(), match.Groups[2].Value.Trim());
                }

                return fields;
            }
        }
    }
}
