// What the future AspNetCore.Simple.MsTest.Sdk package would contribute (simulated).
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SpikeAssertions;

namespace Spike.MSTest;

public static class MsTestAssertExtensions
{
    // MSTest's own Assert.That returns an Assert instance -> classic extension method that forwards.
    // In the real refactor these forwarders would be source-generated.
    public static void IsTrue(this Assert _,
                              bool condition,
                              string because,
                              string fix,
                              [CallerArgumentExpression(nameof(condition))] string expression = "")
    {
        AssertThat.Instance.IsTrue(condition, because, fix, expression);
    }
}

public static class MsTestUniformEntry
{
    // Uniform entry for all three frameworks: Assert.Expect works on MSTest's Assert too (no member named Expect).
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
        Failure.Factory = message => new AssertFailedException(message);
    }
}
