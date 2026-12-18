using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// Supplies one row for every value of the enum. Use it on a <c>[Test]</c>; every row starts with the enum value, followed by the extra parameters.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class EnumTestCaseAttribute<T>(params object[] parameters) : UntypedDataSourceGeneratorAttribute
        where T : Enum
    {
        /// <summary>Extra parameters appended to every row.</summary>
        public object[] Parameters { get; } = parameters;

        /// <inheritdoc />
        protected override IEnumerable<Func<object?[]>> GenerateDataSources(DataGeneratorMetadata dataGeneratorMetadata)
        {
            foreach (var row in GetRows(TestMethodResolver.Resolve(dataGeneratorMetadata)))
            {
                var values = row;
                yield return () => values;
            }
        }

        /// <summary>The rows of the given test method: the request (or enum value) first, followed by the extra parameters.</summary>
        /// <param name="testMethod">The test method the attribute sits on.</param>
        /// <returns>One row per request file (or enum value).</returns>
        public IReadOnlyCollection<object[]> GetRows(MethodInfo testMethod)
        {
            return RequestCaseData.Enum<T>(Parameters).ToList();
        }
    }
}