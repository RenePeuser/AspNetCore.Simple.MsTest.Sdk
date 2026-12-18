using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;
using Extensions.Pack;

namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>
    /// Framework-neutral test data of the request locator and enum test case attributes. The attributes of the
    /// framework packages (MSTest, xUnit) only translate the rows into the data source type of their framework.
    /// </summary>
    internal static class RequestCaseData
    {
        /// <summary>
        /// Rows for all embedded request json files next to the test class (namespace of the class plus
        /// <c>.Requests</c>). Generic test classes are handled.
        /// </summary>
        internal static IEnumerable<object[]> Dynamic(MethodInfo methodInfo,
                                                      object[] parameters)
        {
            var declaringType = methodInfo.DeclaringType;

            if (declaringType.IsNull())
            {
                yield break;
            }

            if (declaringType.FullName.IsNullOrWhiteSpace())
            {
                yield break;
            }

            // This handles generic test class use cases
            var fullName = declaringType.FullName.Split('[').First();

            var folderPath = fullName.Replace($".{declaringType.Name}", string.Empty);
            var currentPath = $"{folderPath}.Requests";

            foreach (var row in Rows(declaringType, currentPath, parameters))
            {
                yield return row;
            }
        }

        /// <summary>
        /// Rows for all embedded request json files in the given folder. An empty folder falls back to the
        /// namespace of the test class plus <c>.Requests</c>.
        /// </summary>
        internal static IEnumerable<object[]> Static(string requestFolder,
                                                     MethodInfo methodInfo,
                                                     object[] parameters)
        {
            var currentPath = requestFolder;
            var declaringType = methodInfo.DeclaringType;

            if (declaringType.IsNull())
            {
                yield break;
            }

            // Automatically determine folder path if no explicit folder is provided.
            if (currentPath.IsNullOrWhiteSpace())
            {
                if (declaringType.FullName.IsNullOrWhiteSpace())
                {
                    yield break;
                }

                // Remove the class name portion from the full namespace and append ".Requests".
                var folderPath = declaringType.FullName.Replace($".{declaringType.Name}", string.Empty);
                currentPath = $"{folderPath}.Requests";
            }

            foreach (var row in Rows(declaringType, currentPath, parameters))
            {
                yield return row;
            }
        }

        /// <summary>
        /// One row per value of the enum, the value first, followed by the extra parameters.
        /// </summary>
        internal static IEnumerable<object[]> Enum<T>(object[] parameters)
            where T : Enum
        {
            if (typeof(T).IsEnum.IsFalse())
            {
                yield break;
            }

            var useCases = System.Enum.GetValues(typeof(T)).ToListOfType<T>();

            foreach (var useCase in useCases)
            {
                yield return Row(useCase, parameters);
            }
        }

        /// <summary>
        /// Display name of one row: the test method name and the flattened row values.
        /// </summary>
        internal static string DisplayName(MethodInfo methodInfo,
                                           object?[]? data)
        {
            if (data is null)
            {
                return methodInfo.Name;
            }

            // Flatten the data items into a comma-separated string and combine with the method name.
            var dataDisplay = string.Join(", ", data.Select(item => item?.ToString() ?? "null"));

            return $"{methodInfo.Name} ({dataDisplay})";
        }

        private static IEnumerable<object[]> Rows(Type declaringType,
                                                  string currentPath,
                                                  object[] parameters)
        {
            // Fetch all manifest resource names from the assembly.
            var manifestResourceNames = declaringType.Assembly.GetManifestResourceNames();

            // Filter to only include JSON (or, for an XML api, XML) files that contain the computed or provided path.
            var useCases = manifestResourceNames.Where(file => file.Contains(currentPath) && (file.EndWith(".json") || file.EndWith(".xml")))
                                                .Select(item => item.Split('.').TakeLast(2).Aggregate((a,
                                                                                                       b) => $"{a}.{b}"))
                                                .ToImmutableList();

            foreach (var useCase in useCases)
            {
                yield return Row(useCase, parameters);
            }
        }

        private static object[] Row(object useCase,
                                    object[] parameters)
        {
            return [useCase, .. parameters];
        }
    }
}
