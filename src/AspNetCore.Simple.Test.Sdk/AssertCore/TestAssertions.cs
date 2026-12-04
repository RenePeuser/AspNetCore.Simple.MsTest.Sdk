namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>
    /// The framework-neutral implementation of the asserts. The check, the rendered report and the
    /// failure all live here exactly once; a test framework only adds a thin entry point in front
    /// (for MSTest the <c>Assert.That.*</c> extension methods) and the exception type via <see cref="Failure"/>.
    /// Every member takes the assembly of the test explicitly: the entry point of the framework reads it
    /// with <c>Assembly.GetCallingAssembly()</c>, because only the entry point stands directly in the test.
    /// </summary>
    internal sealed partial class TestAssertions
    {
        private TestAssertions()
        {
        }

        /// <summary>Gets the shared, stateless instance.</summary>
        internal static TestAssertions Instance { get; } = new();
    }
}
