using System;
using NUnit.Framework;
using SpikeAssertions;

namespace Spike.NUnit;

[TestFixture]
public sealed class SpikeTests
{
    private const string Because = "the spike must prove identical output";
    private const string Fix = "check the framework adapter";

    [Test]
    public void Positive_Should_Pass()
    {
        Assert.Expect.IsTrue(1 + 1 == 2, because: Because, fix: Fix);
    }

    [Test]
    public void MustFail_Should_Throw_Native_Exception_With_Identical_Message()
    {
        Exception? caught = null;
        try
        {
            Assert.Expect.IsTrue(1 + 1 == 3, because: Because, fix: Fix);
        }
        catch (Exception exception)
        {
            caught = exception;
        }

        if (caught is null || caught.GetType() != typeof(AssertionException)
                           || caught.Message != AssertThat.Message("1 + 1 == 3", Because, Fix))
        {
            throw new InvalidOperationException($"Unexpected: {caught?.GetType()} / {caught?.Message}");
        }
    }

    [Test]
    public void Native_NUnit_Constraint_Assert_Still_Works_Side_By_Side()
    {
        Assert.That(1 + 1, Is.EqualTo(2));
    }

    /// <summary>Only with SPIKE_DEMO=1: lets the runner show how it reports a real failure.</summary>
    [Test]
    public void Demo_Real_Failure_As_Reported_By_Runner()
    {
        if (Environment.GetEnvironmentVariable("SPIKE_DEMO") != "1")
        {
            return;
        }

        Assert.Expect.IsTrue(1 + 1 == 3, because: Because, fix: Fix);
    }
}
