using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;
using TUnit.Assertions.Exceptions;

namespace MinimalApi.Xml.TUnit.Test
{
    /// <summary>
    /// A failing assert of the sdk has to reach the TUnit runner as <see cref="AssertionException"/>: the test shows
    /// as failed with the sdk's report, not as an unexpected error.
    /// </summary>
    public sealed class FailureTests
    {
        [Test]
        public async Task Failing_Http_Assert_Should_Throw_AssertionException_With_The_Sdk_Report()
        {
            var failure = await Assert.Expect.ThrowsAsync<AssertionException>(() => ApiHostFixture.Client.AssertPostAsync<EchoRequestResponse>("api/v1/persons/echo-request",
                                                                                                                                     "Goku.xml",
                                                                                                                                     "DoesNotExist.json"),
                                                                       because: "a snapshot reference that does not exist is a failed assert.",
                                                                       fix: "Check the snapshot handler: it reports the unresolved reference.");

            Assert.Expect.IsTrue(failure.Message.Contains("DoesNotExist.json", System.StringComparison.Ordinal),
                               because: "the report names the snapshot the author wrote.",
                               fix: "Check the snapshot handler: it prints the unresolved reference.");
        }

        [Test]
        public void Failing_Assert_That_Should_Throw_AssertionException()
        {
            var failure = Assert.Expect.Throws<AssertionException>(() => Assert.Expect.IsTrue(1 + 1 == 3,
                                                                                    because: "the sum is wrong on purpose.",
                                                                                    fix: "none, this must fail."),
                                                           because: "a failing assert has to throw the native exception of the framework.",
                                                           fix: "Check TUnitFrameworkAdapter.CreateFailure.");

            Assert.Expect.AreEqual(typeof(AssertionException), failure.GetType(),
                                   because: "the runner shows AssertionException as failed, any other type as error.",
                                   fix: "Check TUnitFrameworkAdapter.CreateFailure.");
        }
    }
}