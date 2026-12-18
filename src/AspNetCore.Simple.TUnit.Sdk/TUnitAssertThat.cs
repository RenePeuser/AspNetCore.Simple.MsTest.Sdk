using System.Runtime.CompilerServices;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// Entry point <c>Assert.Expect</c> for TUnit tests. TUnit's own <c>Assert.That(...)</c> is a method, so the
    /// property that carries the asserts of this sdk needs another name than <c>That</c> (CS0119). The property
    /// captures the assembly of the test, the asserts of the returned value use it, so reports and settings resolve
    /// per test assembly, exactly like in the MSTest package.
    /// </summary>
    public static class TUnitAssertExtensions
    {
#pragma warning disable CA1034 // the extension block is no nested type, the analyzer sees the compiler generated marker type
        extension(Assert)
        {
            /// <summary>
            /// The asserts of the sdk with outputs written for humans and ai: <c>Assert.Expect.AreEqual(...)</c>.
            /// TUnit's own asserts stay available side by side: <c>await Assert.That(x).IsEqualTo(y)</c>.
            /// </summary>
            public static AssertThat Expect
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get => new(System.Reflection.Assembly.GetCallingAssembly());
            }
        }
#pragma warning restore CA1034
    }

    /// <summary>
    /// The asserts of the sdk for TUnit, bound to the assembly of the test that asked for them.
    /// </summary>
    public sealed partial class AssertThat
    {
        private readonly System.Reflection.Assembly _callingAssembly;

        internal AssertThat(System.Reflection.Assembly callingAssembly)
        {
            _callingAssembly = callingAssembly;
        }
    }
}