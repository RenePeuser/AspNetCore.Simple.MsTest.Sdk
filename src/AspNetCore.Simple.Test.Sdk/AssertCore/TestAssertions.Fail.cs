using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;
using AspNetCore.Simple.Test.Sdk.Outputs.Builders;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>Fail</c> with an already rendered message.</summary>
        internal void Fail(string message)
        {
            throw Failure.Create(message);
        }

        /// <summary>Neutral logic of <c>Fail</c> with because/fix.</summary>
        internal void Fail(string because,
                           string fix,
                           string? details,
                           string callerFilePath,
                           string callerMemberName,
                           int callerLineNumber,
                           Assembly callingAssembly)
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            assertOutputHelper.BuildHeader(sb, "ASSERTION FAILED - UNREACHABLE STATE");

            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            assertOutputHelper.BuildProblemSection(sb, "The test reached a point it was never supposed to reach.");

            if (!string.IsNullOrWhiteSpace(details))
            {
                assertOutputHelper.BuildDetailsSectionHeader(sb);
                sb.AppendLine(details);
                sb.AppendLine();
            }

            assertOutputHelper.BuildContextSection(sb, because);
            assertOutputHelper.BuildFixSection(sb, fix);
            assertOutputHelper.BuildFooter(sb);

            throw Failure.Create(sb.ToString());
        }

        /// <summary>Neutral logic of <c>FailWithObjectToArrayMismatch</c>.</summary>
        internal void FailWithObjectToArrayMismatch(string expectedResultParameterName,
                                                    string targetTypeFullName,
                                                    string expectedJson,
                                                    string currentJson,
                                                    string sourceFilePath,
                                                    int sourceLineNumber,
                                                    string memberName,
                                                    Assembly callingAssembly)
        {
            var jsonTypeMismatchOutputBuilder = HttpClientAssertExtensions.GetService<IJsonTypeMismatchOutputBuilder>(callingAssembly);

            var message = jsonTypeMismatchOutputBuilder.BuildObjectToArrayMismatch(expectedResultParameterName,
                                                                                   targetTypeFullName,
                                                                                   expectedJson,
                                                                                   currentJson,
                                                                                   sourceFilePath,
                                                                                   sourceLineNumber,
                                                                                   memberName);

            throw Failure.Create(message);
        }

        /// <summary>Neutral logic of <c>FailWithArrayToObjectMismatch</c>.</summary>
        internal void FailWithArrayToObjectMismatch(string expectedResultParameterName,
                                                    string targetTypeFullName,
                                                    string expectedJson,
                                                    string currentJson,
                                                    string sourceFilePath,
                                                    int sourceLineNumber,
                                                    string memberName,
                                                    Assembly callingAssembly)
        {
            var jsonTypeMismatchOutputBuilder = HttpClientAssertExtensions.GetService<IJsonTypeMismatchOutputBuilder>(callingAssembly);

            var message = jsonTypeMismatchOutputBuilder.BuildArrayToObjectMismatch(expectedResultParameterName,
                                                                                   targetTypeFullName,
                                                                                   expectedJson,
                                                                                   currentJson,
                                                                                   sourceFilePath,
                                                                                   sourceLineNumber,
                                                                                   memberName);

            throw Failure.Create(message);
        }
    }
}
