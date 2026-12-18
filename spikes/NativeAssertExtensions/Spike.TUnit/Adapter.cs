// What the future AspNetCore.Simple.TUnit.Sdk package would contribute (simulated).
using System.Runtime.CompilerServices;
using SpikeAssertions;
using TUnit.Assertions.Exceptions;

namespace SpikeTUnit;

public static class TUnitAssertExtensions
{
    extension(TUnit.Assertions.Assert)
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
