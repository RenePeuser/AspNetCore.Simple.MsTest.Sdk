using System;
using SpikeAssertions;
using Xunit;
using Xunit.Sdk;

namespace Spike.Xunit;

public sealed class SpikeTests
{
    private const string Because = "the spike must prove identical output";
    private const string Fix = "check the framework adapter";
    private static readonly int[] Numbers = [1, 2, 3];

    [Fact]
    public void Positive_Should_Pass()
    {
        Assert.That.IsTrue(1 + 1 == 2, because: Because, fix: Fix);
    }

    [Fact]
    public void Uniform_Expect_Entry_Should_Work_On_Xunit()
    {
        Assert.Expect.IsTrue(1 + 1 == 2, because: Because, fix: Fix);
    }

    [Fact]
    public void MustFail_Should_Throw_Native_Exception_With_Identical_Message()
    {
        Exception? caught = null;
        try
        {
            Assert.That.IsTrue(1 + 1 == 3, because: Because, fix: Fix);
        }
        catch (Exception exception)
        {
            caught = exception;
        }

        Assert.NotNull(caught);
        Assert.Equal(typeof(XunitException), caught.GetType());
        Assert.Equal(AssertThat.Message("1 + 1 == 3", Because, Fix), caught.Message);
    }

    [Fact]
    public void Native_Xunit_Asserts_Still_Work_Side_By_Side()
    {
        Assert.True(true);
        Assert.Equal(2, 1 + 1);
        Assert.Contains(2, Numbers);
    }

    /// <summary>Only with SPIKE_DEMO=1: lets the runner show how it reports a real failure.</summary>
    [Fact]
    public void Demo_Real_Failure_As_Reported_By_Runner()
    {
        if (Environment.GetEnvironmentVariable("SPIKE_DEMO") != "1")
        {
            return;
        }

        Assert.That.IsTrue(1 + 1 == 3, because: Because, fix: Fix);
    }
}
