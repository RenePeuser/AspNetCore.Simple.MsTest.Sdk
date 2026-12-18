using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;
using Xunit;
using Xunit.Sdk;

namespace MinimalApi.Xml.XUnit.V3.Test
{
    /// <summary>
    /// A failing assert of the sdk has to reach the xUnit runner as <see cref="XunitException"/>: the test shows
    /// as failed with the sdk's report, not as an unexpected error.
    /// </summary>
    public sealed class FailureTests
    {
        [Fact]
        public async Task Failing_Http_Assert_Should_Throw_XunitException_With_The_Sdk_Report()
        {
            var failure = await Assert.ThrowsAnyAsync<XunitException>(() => ApiHostFixture.Client.AssertPostAsync<EchoRequestResponse>("api/v1/persons/echo-request",
                                                                                                                                      "Goku.xml",
                                                                                                                                      "DoesNotExist.json"));

            Assert.That.IsTrue(failure.Message.Contains("DoesNotExist.json", System.StringComparison.Ordinal),
                               because: "the report names the snapshot the author wrote.",
                               fix: "Check the snapshot handler: it prints the unresolved reference.");
        }

        [Fact]
        public void Failing_Assert_That_Should_Throw_XunitException()
        {
            var failure = Assert.ThrowsAny<XunitException>(() => Assert.That.IsTrue(1 + 1 == 3,
                                                                                    because: "the sum is wrong on purpose.",
                                                                                    fix: "none, this must fail."));

            Assert.Equal(typeof(XunitException), failure.GetType());
        }
    }
}