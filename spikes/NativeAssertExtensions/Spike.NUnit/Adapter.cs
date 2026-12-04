// What the future AspNetCore.Simple.NUnit.Sdk package would contribute (simulated).
using System.Runtime.CompilerServices;
using NUnit.Framework;
using SpikeAssertions;

namespace Spike.NUnit;

public static class NUnitAssertExtensions
{
    // Attempt B (fallback): Assert.That is taken by NUnit's own That(...) methods (CS0119, see AttemptA_That.cs),
    // so the same core instance is exposed under a different name on NUnit's Assert.
    extension(Assert)
    {
        public static AssertThat Expect => AssertThat.Instance;
    }
}

internal static class Registration
{
    [ModuleInitializer]
    internal static void Register()
    {
        Failure.Factory = message => new AssertionException(message);
    }
}
