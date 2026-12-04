using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using AspNetCore.Simple.Test.Sdk.Helpers;
using Extensions.Pack;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers
{
    internal static class AddAssertOutputHelperExtension
    {
        public static void AddAssertOutputHelper(this IServiceCollection services)
        {
            services.AddTestContextHelper();
            services.AddOutputModeService();
            services.AddSingletonIfNotExists<IAssertOutputHelper, AssertOutputHelper>();
        }
    }

    /// <summary>
    /// Builds the standard sections of an assert failure: Header, Test Info, Problem, Details, Context, Fix.
    /// </summary>
    internal interface IAssertOutputHelper
    {
        void BuildHeader(StringBuilder sb,
                         string failureTitle);

        void BuildTestInfoSection(StringBuilder sb,
                                  string callerFilePath,
                                  string callerMemberName,
                                  int callerLineNumber,
                                  Assembly? callingAssembly = null);

        void BuildProblemSection(StringBuilder sb,
                                 string problemDescription);

        void BuildDetailsSectionHeader(StringBuilder sb);

        void BuildContextSection(StringBuilder sb,
                                 string because);

        void BuildFixSection(StringBuilder sb,
                             string primaryFix,
                             params string[] additionalOptions);

        void BuildFooter(StringBuilder sb);
    }

    /// <summary>
    /// Shared builder for beautiful, consistent assert failure outputs. The decorator is the one bound
    /// to the consumer test assembly - see AddTextDecorator.
    /// </summary>
    internal sealed partial class AssertOutputHelper(ITextDecorator textDecorator,
                                                     ITestContextHelper testContextHelper,
                                                     IOutputModeService outputModeService) : IAssertOutputHelper
    {
        // The helper is a stateless singleton, the report is built up per failure: every section call
        // records into the report that belongs to the StringBuilder of that failure.
        private readonly ConditionalWeakTable<StringBuilder, AssertReport> _reports = new();

        private AssertReport Report(StringBuilder sb)
        {
            return _reports.GetValue(sb, _ => new AssertReport());
        }

        /// <summary>
        /// Builds the standard header section for assert failures.
        /// Format: ❌ {failureTitle}
        /// </summary>
        public void BuildHeader(StringBuilder sb,
                                       string failureTitle)
        {
            Report(sb).Title = failureTitle;

            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine(textDecorator.Error("══════════════════════════════════════════════════════════════"));
            sb.AppendLine(textDecorator.Error(OutputSymbol.Failure, $"{failureTitle}"));
            sb.AppendLine(textDecorator.Error("══════════════════════════════════════════════════════════════"));
            sb.AppendLine();
        }

        /// <summary>
        /// Builds the standard Test Information section.
        /// Shows: Project, Class, Method, Line, File (clickable URI)
        /// </summary>
        public void BuildTestInfoSection(StringBuilder sb,
                                                string callerFilePath,
                                                string callerMemberName,
                                                int callerLineNumber,
                                                Assembly? callingAssembly = null)
        {
            var projectName = callingAssembly?.GetName().Name ?? GetProjectNameFromPath(callerFilePath);

            var className = callingAssembly != null
                                ? testContextHelper.ExtractFullyQualifiedClassName(callerFilePath, callingAssembly)
                                : GetClassNameFromPath(callerFilePath);

            var report = Report(sb);
            report.Project = projectName;
            report.Class = className;
            report.Method = callerMemberName;
            report.Line = callerLineNumber;
            report.File = callerFilePath;

            var fileUri = $"file:///{callerFilePath.Replace('\\', '/')}:{callerLineNumber}";

            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Information, "Test Information"));
            sb.AppendLine(textDecorator.Dim("──────────────────────────────────────────────────────────────"));
            sb.AppendLine();
            sb.AppendLine($"{"Project",-10} : {projectName}");
            sb.AppendLine($"{"Class",-10} : {className}");
            sb.AppendLine($"{"Method",-10} : {callerMemberName}");
            sb.AppendLine($"{"Line",-10} : {callerLineNumber}");
            sb.AppendLine($"{"File",-10} : {fileUri}");
            sb.AppendLine();
        }

        /// <summary>
        /// Builds the Problem section header.
        /// </summary>
        public void BuildProblemSection(StringBuilder sb,
                                               string problemDescription)
        {
            Report(sb).Problem = problemDescription;

            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Warning, "Problem"));
            sb.AppendLine(textDecorator.Dim("──────────────────────────────────────────────────────────────"));
            sb.AppendLine();
            sb.AppendLine(problemDescription);
            sb.AppendLine();
        }

        /// <summary>
        /// Builds the Details section header (caller must add detail lines).
        /// </summary>
        public void BuildDetailsSectionHeader(StringBuilder sb)
        {
            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Details, "Details"));
            sb.AppendLine(textDecorator.Dim("──────────────────────────────────────────────────────────────"));
            sb.AppendLine();

            // Everything the caller appends from here until the next section are the detail lines.
            Report(sb).DetailsStart = sb.Length;
        }

        /// <summary>
        /// Builds the Context (Why) section.
        /// </summary>
        public void BuildContextSection(StringBuilder sb,
                                               string because)
        {
            var report = Report(sb);
            report.CaptureDetails(sb);
            report.Because = because;

            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Context, "Context (Why this matters)"));
            sb.AppendLine(textDecorator.Dim("──────────────────────────────────────────────────────────────"));
            sb.AppendLine();
            sb.AppendLine(because);
            sb.AppendLine();
        }

        /// <summary>
        /// Builds the Fix (How) section with multiple options.
        /// </summary>
        public void BuildFixSection(StringBuilder sb,
                                           string primaryFix,
                                           params string[] additionalOptions)
        {
            var report = Report(sb);
            report.CaptureDetails(sb);
            report.Fix = primaryFix;
            report.AdditionalFixes = additionalOptions ?? [];

            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Success, "Suggested Fix"));
            sb.AppendLine(textDecorator.Dim("──────────────────────────────────────────────────────────────"));
            sb.AppendLine();
            sb.AppendLine($"Option 1: {primaryFix}");

            if (additionalOptions != null && additionalOptions.Length > 0)
            {
                for (var i = 0; i < additionalOptions.Length; i++)
                {
                    sb.AppendLine();
                    sb.AppendLine($"Option {i + 2}: {additionalOptions[i]}");
                }
            }

            sb.AppendLine();
        }

        /// <summary>
        /// Builds the standard footer.
        /// </summary>
        public void BuildFooter(StringBuilder sb)
        {
            sb.AppendLine(textDecorator.Dim("══════════════════════════════════════════════════════════════"));

            var report = Report(sb);
            _reports.Remove(sb);

            switch (outputModeService.GetOutputMode())
            {
                case OutputMode.Ai:
                    // The human text was only the scaffold - the failure is the structured JSON.
                    sb.Clear();
                    sb.Append(report.ToJson());

                    break;

                case OutputMode.Hybrid:
                    sb.AppendLine();
                    sb.AppendLine(new string('=', 80));
                    sb.AppendLine("===== AI OUTPUT (JSON) =====");
                    sb.AppendLine(new string('=', 80));
                    sb.AppendLine();
                    sb.AppendLine(report.ToJson());

                    break;
            }
        }

        /// <summary>
        /// Extracts project name from file path.
        /// </summary>
        private static string GetProjectNameFromPath(string filePath)
        {
#pragma warning disable CA1031 // Do not catch general exception types - fallback to Unknown is acceptable
            try
            {
                var pathSegments = filePath.Replace("\\", "/").Split('/');

                // Look for .csproj pattern or common project folder names
                for (var i = pathSegments.Length - 1; i >= 0; i--)
                {
                    if (pathSegments[i].EndsWith(".Test", StringComparison.OrdinalIgnoreCase) ||
                        pathSegments[i].EndsWith("Tests", StringComparison.OrdinalIgnoreCase))
                    {
                        return pathSegments[i];
                    }
                }

                // Fallback: return parent folder of file
                return pathSegments[^2];
            }
            catch
            {
                return "Unknown";
            }
#pragma warning restore CA1031
        }

        /// <summary>
        /// Extracts class name from file path.
        /// </summary>
        private static string GetClassNameFromPath(string filePath)
        {
#pragma warning disable CA1031 // Do not catch general exception types - fallback to Unknown is acceptable
            try
            {
                return System.IO.Path.GetFileNameWithoutExtension(filePath);
            }
            catch
            {
                return "Unknown";
            }
#pragma warning restore CA1031
        }

        /// <summary>The structured content of one failure, collected while the sections are built.</summary>
        private sealed partial class AssertReport
        {
            [GeneratedRegex("\u001b\\[[0-9;]*m")]
            private static partial Regex AnsiEscape();

            [GeneratedRegex("[^A-Z0-9]+")]
            private static partial Regex NonCodeChars();

            public string Title { get; set; } = string.Empty;

            public string? Project { get; set; }

            public string? Class { get; set; }

            public string? Method { get; set; }

            public int Line { get; set; }

            public string? File { get; set; }

            public string Problem { get; set; } = string.Empty;

            public int DetailsStart { get; set; } = -1;

            public IReadOnlyList<string> Details { get; private set; } = [];

            public string Because { get; set; } = string.Empty;

            public string Fix { get; set; } = string.Empty;

            public string[] AdditionalFixes { get; set; } = [];

            public void CaptureDetails(StringBuilder sb)
            {
                // Only the first section after Details closes it.
                if (DetailsStart < 0)
                {
                    return;
                }

                Details = AnsiEscape().Replace(sb.ToString(DetailsStart, sb.Length - DetailsStart), string.Empty)
                                    .Split('\n')
                                    .Select(l => l.TrimEnd('\r').TrimEnd())
                                    .Where(l => l.Length > 0)
                                    .ToList();

                DetailsStart = -1;
            }

            public string ToJson()
            {
                var output = new
                {
                    errorCode = ToErrorCode(Title),
                    severity = "error",
                    title = Title,
                    project = Project,
                    @class = Class,
                    method = Method,
                    file = File,
                    line = Line,
                    problem = Problem,
                    details = Details,
                    because = Because,
                    suggestedFix = Fix,
                    alternativeFixes = AdditionalFixes
                };

                return JsonConvert.SerializeObject(output, Formatting.Indented);
            }

            private static string ToErrorCode(string title)
            {
                var code = NonCodeChars().Replace(title.ToUpperInvariant(), "_").Trim('_');

                return code.Length == 0 ? "ASSERTION_FAILED" : code;
            }
        }
    }
}