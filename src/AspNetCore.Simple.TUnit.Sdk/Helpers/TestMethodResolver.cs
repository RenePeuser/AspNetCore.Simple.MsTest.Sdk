using System;
using System.Linq;
using System.Reflection;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>Finds the reflection method of a test from the metadata TUnit hands to a data source.</summary>
    internal static class TestMethodResolver
    {
        private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        internal static MethodInfo Resolve(DataGeneratorMetadata dataGeneratorMetadata)
        {
            var metadata = dataGeneratorMetadata.TestInformation
                           ?? throw new InvalidOperationException("TUnit gave the data source no test method; use the attribute on a [Test] method.");

            var parameterTypes = metadata.Parameters.Select(parameter => parameter.Type).ToArray();

            return metadata.Class.Type
                           .GetMethods(Flags)
                           .First(method => method.Name == metadata.Name
                                            && method.GetParameters().Select(parameter => parameter.ParameterType).SequenceEqual(parameterTypes));
        }
    }
}