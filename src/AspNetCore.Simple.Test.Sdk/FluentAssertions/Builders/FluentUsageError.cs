using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System;

namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>
    /// Builds the message for a fluent chain that is used wrongly in a way no type-state can prevent, because
    /// it depends on a runtime value (a parameter or header name given twice, a parameter no placeholder takes). Same layout as the sdk's
    /// assertion output: what happened, why it is a problem, how to fix it, and where in the test.
    /// </summary>
    internal static class FluentUsageError
    {
        private const string Separator = "──────────────────────────────────────────────────────────────";

        private const string Banner = "══════════════════════════════════════════════════════════════";

        internal static ArgumentException DuplicateParameter(string entryPoint,
                                                             string placeholder,
                                                             object? firstValue,
                                                             object? secondValue,
                                                             Assembly callingAssembly,
                                                             string callerFilePath,
                                                             string callerMemberName,
                                                             int callerLineNumber)
        {
            var nakedName = placeholder.Trim('$');

            return Build(title: "PLACEHOLDER PARAMETER SET TWICE",
                         what: [$"{"Parameter",-10} : {placeholder}", $"{"First",-10} : {Format(firstValue)}", $"{"Second",-10} : {Format(secondValue)}"],
                         why: ["A placeholder is replaced by exactly ONE value. The engine takes the first one and the",
                               "second is silently dropped - the request would not send what the test says it sends."],
                         fix: ["Set every parameter once per chain. To send another value, branch a stored stage:"],
                         fixCode: ["var request = " + entryPoint + ";",
                                   "",
                                   "await request.WithParameter(\"" + nakedName + "\", " + Format(firstValue) + ")…ExecuteAsync();",
                                   "await request.WithParameter(\"" + nakedName + "\", " + Format(secondValue) + ")…ExecuteAsync();"],
                         callingAssembly,
                         callerFilePath,
                         callerMemberName,
                         callerLineNumber);
        }

        internal static ArgumentException DuplicateHeader(string header,
                                                          string firstValue,
                                                          string secondValue,
                                                          Assembly callingAssembly,
                                                          string callerFilePath,
                                                          string callerMemberName,
                                                          int callerLineNumber)
        {
            return Build(title: "REQUEST HEADER SET TWICE",
                         what: [$"{"Header",-10} : {header}", $"{"First",-10} : {Format(firstValue)}", $"{"Second",-10} : {Format(secondValue)}"],
                         why: ["Header names are case-insensitive and a header is set once per chain. Keeping only one",
                               "of the two values would silently send something else than the test reads."],
                         fix: ["Set the header once. For several values send them as one comma-separated value,",
                               "for another value branch a stored stage:"],
                         fixCode: [".WithHeader(\"" + header + "\", \"" + firstValue + ", " + secondValue + "\")"],
                         callingAssembly,
                         callerFilePath,
                         callerMemberName,
                         callerLineNumber);
        }

        // Credentials never appear in clear text: test tokens are often real ones, and this message ends up in CI logs.
        internal static ArgumentException DuplicateAuthorization(string firstValue,
                                                                 string secondValue,
                                                                 Assembly callingAssembly,
                                                                 string callerFilePath,
                                                                 string callerMemberName,
                                                                 int callerLineNumber)
        {
            return Build(title: "CREDENTIALS SET TWICE",
                         what: [$"{"First",-10} : {DescribeAuthorization(firstValue)}", $"{"Second",-10} : {DescribeAuthorization(secondValue)}"],
                         why: ["A request carries one Authorization header. WithBearerToken, WithoutAuthorization and",
                               "WithHeader(\"Authorization\", …) all set it - keeping one would silently send other credentials",
                               "than the test reads."],
                         fix: ["Set the credentials once per chain. For other credentials branch a stored stage:"],
                         fixCode: ["var request = Client.AssertGet(url);",
                                   "",
                                   "await request.WithBearerToken(adminToken)…ExecuteAsync();",
                                   "await request.WithoutAuthorization()…ExecuteAsync();"],
                         callingAssembly,
                         callerFilePath,
                         callerMemberName,
                         callerLineNumber);
        }

        private static string DescribeAuthorization(string value)
        {
            if (value.Length == 0)
            {
                return "WithoutAuthorization()";
            }

            var scheme = value.Split(' ', 2)[0];

            return $"Authorization: {scheme} *** (hidden)";
        }

        internal static ArgumentException DuplicateQueryParameter(string key,
                                                                  string firstValue,
                                                                  object? secondValue,
                                                                  Assembly callingAssembly,
                                                                  string callerFilePath,
                                                                  string callerMemberName,
                                                                  int callerLineNumber)
        {
            return Build(title: "QUERY PARAMETER SET TWICE",
                         what: [$"{"Key",-10} : {key}", $"{"First",-10} : {Format(firstValue)}", $"{"Second",-10} : {Format(secondValue)}"],
                         why: ["Query keys are matched case-insensitively and set once per chain. Sent twice, the endpoint",
                               "binds only one of the two values - the test would not check what it reads."],
                         fix: ["Set the key once. For several values pass ONE collection (sent as key=a&key=b),",
                               "for another value branch a stored stage:"],
                         fixCode: [".WithQueryParameter(\"" + key + "\", new[] { " + Format(firstValue) + ", " + Format(secondValue) + " })"],
                         callingAssembly,
                         callerFilePath,
                         callerMemberName,
                         callerLineNumber);
        }

        internal static ArgumentException UnusedParameters(IReadOnlyList<(string Key, object? Value)> parameters,
                                                           string url,
                                                           Assembly callingAssembly,
                                                           string callerFilePath,
                                                           string callerMemberName,
                                                           int callerLineNumber)
        {
            var what = parameters.Select(parameter => $"{"Parameter",-10} : {parameter.Key} = {Format(parameter.Value)}")
                                 .Append($"{"Url",-10} : {url}")
                                 .ToArray();

            var nakedName = parameters[0].Key.Trim('$');

            return Build(title: "PLACEHOLDER PARAMETER NOT USED",
                         what: what,
                         why: ["No placeholder in the url, the request body or the expected response takes this parameter, so",
                               "its value is never sent - the test would not check what it reads. Placeholder names are",
                               "case-sensitive ($ID$ is not \"Id\"), and WithQueryParameter sends its value literally."],
                         fix: ["Use the exact placeholder name, put the placeholder where the value belongs, or remove the",
                               "parameter. For a query value pass the value itself:"],
                         fixCode: [".WithQueryParameter(\"" + nakedName.ToLowerInvariant() + "\", " + Format(parameters[0].Value) + ")"],
                         callingAssembly,
                         callerFilePath,
                         callerMemberName,
                         callerLineNumber);
        }

        private static ArgumentException Build(string title,
                                               string[] what,
                                               string[] why,
                                               string[] fix,
                                               string[] fixCode,
                                               Assembly callingAssembly,
                                               string callerFilePath,
                                               string callerMemberName,
                                               int callerLineNumber)
        {
            var textDecorator = HttpClientAssertExtensions.GetService<ITextDecorator>(callingAssembly);

            var sb = new StringBuilder();

            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine(textDecorator.Error(Banner));
            sb.AppendLine(textDecorator.Error(OutputSymbol.Failure, $"{title}"));
            sb.AppendLine(textDecorator.Error(Banner));
            sb.AppendLine();

            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Information, "Test Information"));
            sb.AppendLine(textDecorator.Dim(Separator));
            sb.AppendLine();
            sb.AppendLine($"{"Method",-10} : {callerMemberName}");
            sb.AppendLine($"{"Line",-10} : {callerLineNumber}");
            sb.AppendLine($"{"File",-10} : file:///{callerFilePath.Replace('\\', '/')}:{callerLineNumber}");
            sb.AppendLine();

            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Warning, "What Happened"));
            sb.AppendLine(textDecorator.Dim(Separator));
            sb.AppendLine();

            foreach (var line in what)
            {
                sb.AppendLine(line);
            }

            sb.AppendLine();

            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Hint, "Why This Fails"));
            sb.AppendLine(textDecorator.Dim(Separator));
            sb.AppendLine();

            foreach (var line in why)
            {
                sb.AppendLine(line);
            }

            sb.AppendLine();

            sb.AppendLine(textDecorator.SectionTitle(OutputSymbol.Success, "How To Fix"));
            sb.AppendLine(textDecorator.Dim(Separator));
            sb.AppendLine();

            foreach (var line in fix)
            {
                sb.AppendLine(line);
            }

            sb.AppendLine();

            foreach (var line in fixCode)
            {
                sb.AppendLine(textDecorator.Success($"    {line}"));
            }

            sb.AppendLine();

            // Not thrown through Failure - the usage error is an ArgumentException - so it passes the gate here.
            return new ArgumentException(FailureOutputConverter.Apply(sb.ToString()));
        }

        private static string Format(object? value)
        {
            return value switch
            {
                null => "null",
                string text => $"\"{text}\"",
                _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty
            };
        }
    }
}
