using System;

namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>
    /// Announces the <see cref="ITestFrameworkAdapter"/> of a test framework package on its assembly, so the core can
    /// find it even when the test only touched types of the core and the package assembly was never loaded by itself.
    /// </summary>
    /// <param name="adapterType">The type that implements <see cref="ITestFrameworkAdapter"/> and has a parameterless constructor.</param>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
    public sealed class TestFrameworkAdapterAttribute(Type adapterType) : Attribute
    {
        /// <summary>
        /// Gets the type that implements <see cref="ITestFrameworkAdapter"/>.
        /// </summary>
        public Type AdapterType { get; } = adapterType;
    }
}
