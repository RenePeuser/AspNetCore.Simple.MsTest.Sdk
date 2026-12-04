using System;
using System.Reflection;
using System.Text;
using AspNetCore.Simple.Test.Sdk.AssertExtensions.Helpers;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsOfType</c>.</summary>
        internal void IsOfType<TExpected>(object? obj,
                                          string because,
                                          string fix,
                                          string objName,
                                          string callerFilePath,
                                          string callerMemberName,
                                          int callerLineNumber,
                                          Assembly callingAssembly)
        {
            var expectedType = typeof(TExpected);

            if (obj is not null && obj.GetType() == expectedType)
            {
                return;
            }

            var output = BuildTypeAssertionOutput(assertionType: TypeAssertionType.IsOfType,
                                                  expectedType: expectedType,
                                                  actualType: obj?.GetType(),
                                                  objName: objName,
                                                  obj: obj,
                                                  because: because,
                                                  fix: fix,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber,
                                                  callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsNotOfType</c>.</summary>
        internal void IsNotOfType<TNotExpected>(object? obj,
                                                string because,
                                                string fix,
                                                string objName,
                                                string callerFilePath,
                                                string callerMemberName,
                                                int callerLineNumber,
                                                Assembly callingAssembly)
        {
            var notExpectedType = typeof(TNotExpected);

            if (obj is null || obj.GetType() != notExpectedType)
            {
                return;
            }

            var output = BuildTypeAssertionOutput(assertionType: TypeAssertionType.IsNotOfType,
                                                  expectedType: notExpectedType,
                                                  actualType: obj.GetType(),
                                                  objName: objName,
                                                  obj: obj,
                                                  because: because,
                                                  fix: fix,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber,
                                                  callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsAssignableTo</c>.</summary>
        internal void IsAssignableTo<TExpected>(object? obj,
                                                string because,
                                                string fix,
                                                string objName,
                                                string callerFilePath,
                                                string callerMemberName,
                                                int callerLineNumber,
                                                Assembly callingAssembly)
        {
            var expectedType = typeof(TExpected);

            if (obj is not null && expectedType.IsAssignableFrom(obj.GetType()))
            {
                return;
            }

            var output = BuildTypeAssertionOutput(assertionType: TypeAssertionType.IsAssignableTo,
                                                  expectedType: expectedType,
                                                  actualType: obj?.GetType(),
                                                  objName: objName,
                                                  obj: obj,
                                                  because: because,
                                                  fix: fix,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber,
                                                  callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsNotAssignableTo</c>.</summary>
        internal void IsNotAssignableTo<TNotExpected>(object? obj,
                                                      string because,
                                                      string fix,
                                                      string objName,
                                                      string callerFilePath,
                                                      string callerMemberName,
                                                      int callerLineNumber,
                                                      Assembly callingAssembly)
        {
            var notExpectedType = typeof(TNotExpected);

            if (obj is null || !notExpectedType.IsAssignableFrom(obj.GetType()))
            {
                return;
            }

            var output = BuildTypeAssertionOutput(assertionType: TypeAssertionType.IsNotAssignableTo,
                                                  expectedType: notExpectedType,
                                                  actualType: obj.GetType(),
                                                  objName: objName,
                                                  obj: obj,
                                                  because: because,
                                                  fix: fix,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber,
                                                  callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        // Private enum for type assertion variants
        private enum TypeAssertionType
        {
            IsOfType,

            IsNotOfType,

            IsAssignableTo,

            IsNotAssignableTo
        }

        // Private helper for building type assertion output
        private static string BuildTypeAssertionOutput(TypeAssertionType assertionType,
                                                       Type expectedType,
                                                       Type? actualType,
                                                       string objName,
                                                       object? obj,
                                                       string because,
                                                       string fix,
                                                       string callerFilePath,
                                                       string callerMemberName,
                                                       int callerLineNumber,
                                                       Assembly callingAssembly)
        {
            var assertOutputHelper = HttpClientAssertExtensions.GetService<IAssertOutputHelper>(callingAssembly);
            var sb = new StringBuilder();

            // Header
            var title = assertionType switch
            {
                TypeAssertionType.IsOfType => "TYPE MISMATCH - EXPECTED EXACT TYPE",
                TypeAssertionType.IsNotOfType => "TYPE MISMATCH - EXPECTED DIFFERENT TYPE",
                TypeAssertionType.IsAssignableTo => "TYPE MISMATCH - EXPECTED ASSIGNABLE TYPE",
                TypeAssertionType.IsNotAssignableTo => "TYPE MISMATCH - EXPECTED NON-ASSIGNABLE TYPE",
                _ => "TYPE MISMATCH"
            };

            assertOutputHelper.BuildHeader(sb, title);

            // Test Information
            assertOutputHelper.BuildTestInfoSection(sb, callerFilePath, callerMemberName,
                                                    callerLineNumber);

            // Problem
            var problem = assertionType switch
            {
                TypeAssertionType.IsOfType => obj is null
                                                  ? $"Expected object to be of type '{expectedType.Name}' but received null."
                                                  : $"Expected object to be exactly of type '{expectedType.Name}' but received '{actualType?.Name}'.",
                TypeAssertionType.IsNotOfType => $"Expected object to NOT be of type '{expectedType.Name}' but it was.",
                TypeAssertionType.IsAssignableTo => obj is null
                                                        ? $"Expected object to be assignable to type '{expectedType.Name}' but received null."
                                                        : $"Expected object to be assignable to type '{expectedType.Name}' but received '{actualType?.Name}'.",
                TypeAssertionType.IsNotAssignableTo => $"Expected object to NOT be assignable to type '{expectedType.Name}' but '{actualType?.Name}' is.",
                _ => "Type mismatch detected."
            };

            assertOutputHelper.BuildProblemSection(sb, problem);

            // Details
            assertOutputHelper.BuildDetailsSectionHeader(sb);
            sb.AppendLine($"{"Variable",-15} : {objName}");
            sb.AppendLine($"{"Expected Type",-15} : {expectedType.FullName ?? expectedType.Name}");
            sb.AppendLine($"{"Actual Type",-15} : {(actualType is not null ? (actualType.FullName ?? actualType.Name) : "null")}");

            if (assertionType is TypeAssertionType.IsAssignableTo or TypeAssertionType.IsNotAssignableTo && actualType is not null)
            {
                sb.AppendLine($"{"Assignable",-15} : {(expectedType.IsAssignableFrom(actualType) ? "Yes" : "No")}");
            }

            if (obj is not null)
            {
                var valueStr = obj.ToString();

                if (valueStr != actualType?.FullName && valueStr != actualType?.Name)
                {
                    sb.AppendLine($"{"Value",-15} : {valueStr}");
                }
            }

            sb.AppendLine();

            // Context (Why)
            assertOutputHelper.BuildContextSection(sb, because);

            // Fix (How)
            var additionalOptions = assertionType switch
            {
                TypeAssertionType.IsOfType => new[] { $"Ensure '{objName}' is instantiated as '{expectedType.Name}' rather than '{actualType?.Name}'", $"Check the factory or constructor creating '{objName}'", $"Verify that '{objName}' is not being cast or converted to a different type" },
                TypeAssertionType.IsNotOfType => new[] { $"Change the type of '{objName}' to something other than '{expectedType.Name}'", $"Review the logic that creates '{objName}' to return a different type", $"Consider using a derived or different type for '{objName}'" },
                TypeAssertionType.IsAssignableTo => new[] { $"Ensure '{actualType?.Name ?? "the type"}' inherits from '{expectedType.Name}' or implements it as an interface", $"Check that '{objName}' is created with the correct derived type", $"Verify the class hierarchy and interface implementations for '{actualType?.Name ?? "the type"}'" },
                TypeAssertionType.IsNotAssignableTo => new[] { $"Check what puts a '{actualType?.Name}' into '{objName}' - it was expected to be anything but a '{expectedType.Name}'", $"Verify the registration or selection order that produced '{objName}'", $"If '{actualType?.Name}' is legitimate here, relax the assertion to the concrete type you want to exclude" },
                _ => Array.Empty<string>()
            };

            assertOutputHelper.BuildFixSection(sb, fix,
                                               additionalOptions);

            // Footer
            assertOutputHelper.BuildFooter(sb);

            return sb.ToString();
        }
    }
}
