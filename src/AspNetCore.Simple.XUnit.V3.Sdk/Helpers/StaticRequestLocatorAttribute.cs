using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace AspNetCore.Simple.XUnit.V3.Sdk
{
    /// <summary>
    /// Supplies one row for every embedded request json file of the given folder. Use it on a <c>[Theory]</c>; every row starts with the request, followed by the extra parameters.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class StaticRequestLocatorAttribute(string requestFolder, params object[] parameters) : DataAttribute
    {
        /// <summary>Embedded resource folder that holds the request json files.</summary>
        public string RequestFolder { get; } = requestFolder;

        /// <summary>Extra parameters appended to every row.</summary>
        public object[] Parameters { get; } = parameters;

        /// <inheritdoc />
        public override ValueTask<IReadOnlyCollection<ITheoryDataRow>> GetData(MethodInfo testMethod,
                                                                                 DisposalTracker disposalTracker)
        {
            IReadOnlyCollection<ITheoryDataRow> rows = RequestCaseData.Static(RequestFolder, testMethod, Parameters)
                .Select(row => (ITheoryDataRow)new TheoryDataRow(row))
                .ToList();

            return new ValueTask<IReadOnlyCollection<ITheoryDataRow>>(rows);
        }

        /// <inheritdoc />
        public override bool SupportsDiscoveryEnumeration()
        {
            return true;
        }
    }
}