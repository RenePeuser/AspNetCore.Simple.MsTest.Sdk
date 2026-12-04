// What the future AspNetCore.Simple.Xunit.Sdk package would contribute (simulated).
using System.Runtime.CompilerServices;
using SpikeAssertions;
using Xunit;
using Xunit.Sdk;

namespace Spike.Xunit;

public static class XunitAssertExtensions
{
    // C# 14 static extension property: adds Assert.That to xUnit's Assert, returning the core instance.
    // No forwarders needed - the core methods are called directly.
    extension(Assert)
    {
        public static AssertThat That => AssertThat.Instance;

        // Uniform entry for all three frameworks.
        public static AssertThat Expect => AssertThat.Instance;
    }
}

internal static class Registration
{
    [ModuleInitializer]
    internal static void Register()
    {
        Failure.Factory = message => new XunitException(message);
    }
}
