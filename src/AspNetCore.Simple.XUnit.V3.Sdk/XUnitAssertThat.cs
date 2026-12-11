using System.Reflection;
using System.Runtime.CompilerServices;
using Xunit;

namespace AspNetCore.Simple.XUnit.V3.Sdk
{
    /// <summary>
    /// Entry point <c>Assert.That</c> for xUnit tests. The property captures the assembly of the test, the asserts
    /// of the returned value use it, so reports and settings resolve per test assembly, exactly like in the MSTest package.
    /// </summary>
    public static class XUnitAssertExtensions
    {
#pragma warning disable CA1034 // the extension block is no nested type, the analyzer sees the compiler generated marker type
        extension(Assert)
        {
            /// <summary>
            /// The asserts of the sdk with outputs written for humans and ai: <c>Assert.That.AreEqual(...)</c>.
            /// </summary>
            public static AssertThat That
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get => new(Assembly.GetCallingAssembly());
            }
        }
#pragma warning restore CA1034
    }

    /// <summary>
    /// The asserts of the sdk for xUnit, bound to the assembly of the test that asked for them.
    /// </summary>
    public sealed partial class AssertThat
    {
        private readonly Assembly _callingAssembly;

        internal AssertThat(Assembly callingAssembly)
        {
            _callingAssembly = callingAssembly;
        }
    }
}