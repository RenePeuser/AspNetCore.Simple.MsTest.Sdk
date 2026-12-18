using System.Threading.Tasks;
using TUnit.Assertions.Exceptions;

namespace MinimalApi.Xml.TUnit.Test.Api.NativeTypes
{
    [Category("TUnit Minimal Api")]
    public class NativeTypesEndpointsTests : ApiTestBase
    {
        [Test]
        public Task Should_Be_Able_To_Fetch_Native_String_As_Well()
        {
            return Client.AssertGetAsync("api/v1/native-types/string", "String only");
        }

        [Test]
        public Task Should_Be_Able_To_Fetch_Native_Int_As_Well()
        {
            return Client.AssertGetAsync<int>("api/v1/native-types/int", expectedResult: "42");
        }

        [Test]
        public async Task Should_Be_Able_To_Fetch_Native_Int_As_Well_Invalid()
        {
            var result = await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertGetAsync<int>("api/v1/native-types/int", expectedResult: "24"),
                                                                                     because: "The endpoint returns 42 and the test declares 24. A bare native type has no property names to diff on, so this is the case where a comparison most easily degrades into 'both sides are just a number, close enough'.",
                                                                                     fix: "Check that the primitive comparison really compares the two values - see the JsonComparisonStep branch for primitive types.")
                                     .ConfigureAwait(false);

            Assert.Expect.Contains(result.Message,
                                 "24",
                                 because: "The expected value has to appear in the output. Without it the author sees only that a number did not match, with no way to tell which side they got wrong.",
                                 fix: "Check that the failure output prints the expected value and not just the actual one - reporting the actual value on both sides is a known failure mode for primitives.");
        }

        [Test]
        public Task Should_Be_Able_To_Fetch_Another_Native_Int()
        {
            // Tests different int value to verify comparison works correctly
            return Client.AssertGetAsync<int>("api/v1/native-types/another-int", expectedResult: "999");
        }

        [Test]
        public Task Should_Be_Able_To_Fetch_Another_Native_String()
        {
            // Tests different string value to verify comparison works correctly
            return Client.AssertGetAsync("api/v1/native-types/another-string", "Different text");
        }

        [Test]
        public Task Should_Be_Able_To_Use_Int_With_Skip_Endpoint_Validation()
        {
            // Test with skipEndpointValidation flag - no actual endpoint call needed
            return Client.AssertGetAsync<int>("api/v1/native-types/int", expectedResult: "42", skipEndpointValidation: true);
        }

        [Test]
        public Task Should_Be_Able_To_Use_String_With_Skip_Endpoint_Validation()
        {
            // Test with skipEndpointValidation flag - no actual endpoint call needed
            return Client.AssertGetAsync("api/v1/native-types/string", "String only", skipEndpointValidation: true);
        }
    }
}