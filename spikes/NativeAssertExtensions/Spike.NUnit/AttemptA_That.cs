// Attempt A: Assert.That as C# 14 static extension property on NUnit's Assert.
// Only compiled with -p:SpikeNUnitThat=true - it does NOT compile:
//   error CS0119: 'Assert.That(bool, NUnitString, string)' is a method, which is not valid in the given context
using NUnit.Framework;
using SpikeAssertions;

namespace Spike.NUnit;

public static class NUnitAssertThatAttempt
{
    extension(Assert)
    {
        public static AssertThat That => AssertThat.Instance;
    }
}

public sealed class AttemptATests
{
    [Test]
    public void Assert_That_IsTrue_On_NUnit()
    {
        Assert.That.IsTrue(true, because: "attempt A", fix: "none");
    }
}
