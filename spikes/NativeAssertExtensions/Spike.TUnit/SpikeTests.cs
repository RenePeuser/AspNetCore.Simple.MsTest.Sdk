using SpikeAssertions;
using TUnit.Assertions.Exceptions;

namespace SpikeTUnit;

public sealed class SpikeTests
{
    private const string Because = "the spike must prove identical output";
    private const string Fix = "check the framework adapter";

    [Test]
    public void Expect_Should_Pass()
    {
        TUnit.Assertions.Assert.Expect.IsTrue(1 + 1 == 2, because: Because, fix: Fix);
    }

    [Test]
    public async Task MustFail_Should_Throw_Native_Exception_With_Identical_Message()
    {
        Exception? caught = null;
        try
        {
            TUnit.Assertions.Assert.Expect.IsTrue(1 + 1 == 3, because: Because, fix: Fix);
        }
        catch (Exception exception)
        {
            caught = exception;
        }

        await Assert.That(caught).IsNotNull();
        await Assert.That(caught!.GetType()).IsEqualTo(typeof(AssertionException));
        await Assert.That(caught.Message).IsEqualTo(AssertThat.Message("1 + 1 == 3", Because, Fix));
    }

    [Test]
    public async Task Native_TUnit_Asserts_Still_Work_Side_By_Side()
    {
        await Assert.That(1 + 1).IsEqualTo(2);
    }

    [Test]
    public void Demo_Real_Failure_As_Reported_By_Runner()
    {
        if (Environment.GetEnvironmentVariable("SPIKE_DEMO") != "1")
        {
            return;
        }

        TUnit.Assertions.Assert.Expect.IsTrue(1 + 1 == 3, because: Because, fix: Fix);
    }
}
