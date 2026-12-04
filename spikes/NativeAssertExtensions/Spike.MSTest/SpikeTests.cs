using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SpikeAssertions;

namespace Spike.MSTest;

[TestClass]
public sealed class SpikeTests
{
    private const string Because = "the spike must prove identical output";
    private const string Fix = "check the framework adapter";

    [TestMethod]
    public void Positive_Should_Pass()
    {
        Assert.That.IsTrue(1 + 1 == 2, because: Because, fix: Fix);
    }

    [TestMethod]
    public void Uniform_Expect_Entry_Should_Work_On_MSTest()
    {
        Assert.Expect.IsTrue(1 + 1 == 2, because: Because, fix: Fix);
    }

    [TestMethod]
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

        Assert.IsNotNull(caught, "IsTrue(false) must throw");
        Assert.AreEqual(typeof(AssertFailedException), caught.GetType());
        Assert.AreEqual(AssertThat.Message("1 + 1 == 3", Because, Fix), caught.Message);
    }

    /// <summary>Only with SPIKE_DEMO=1: lets the runner show how it reports a real failure.</summary>
    [TestMethod]
    public void Demo_Real_Failure_As_Reported_By_Runner()
    {
        if (Environment.GetEnvironmentVariable("SPIKE_DEMO") != "1")
        {
            return;
        }

        Assert.That.IsTrue(1 + 1 == 3, because: Because, fix: Fix);
    }
}
