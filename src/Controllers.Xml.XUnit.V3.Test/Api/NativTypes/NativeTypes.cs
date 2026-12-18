using System.Threading.Tasks;
using Xunit;

namespace Controllers.Xml.XUnit.V3.Test.Api.NativTypes
{
    [Trait("XUnit Controller", "")]
    public class NativeTypes : ApiTestBase
    {
        [Fact]
        public Task Should_Be_Able_To_Fetch_Native_String_As_Well()
        {
            return Client.AssertGetAsync("api/v1/native-types/string", "String only");
        }

        [Fact]
        public Task Should_Be_Able_To_Fetch_Native_Int_As_Well()
        {
            return Client.AssertGetAsync<int>("api/v1/native-types/int", "42");
        }
    }
}