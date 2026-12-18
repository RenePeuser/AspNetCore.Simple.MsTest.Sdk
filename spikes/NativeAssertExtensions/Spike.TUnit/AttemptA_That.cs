// Attempt A: Assert.That as C# 14 static extension property on TUnit's Assert. Opt in with -p:SpikeTUnitThat=true.
using SpikeAssertions;

namespace SpikeTUnit;

public static class TUnitAssertThatAttempt
{
    extension(TUnit.Assertions.Assert)
    {
        public static AssertThat That => AssertThat.Instance;
    }
}

public sealed class AttemptATests
{
    [Test]
    public void Assert_That_IsTrue_On_TUnit()
    {
        TUnit.Assertions.Assert.That.IsTrue(true, because: "attempt A", fix: "none");
    }
}
