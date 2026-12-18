using System.Threading.Tasks;

namespace Controllers.Xml.TUnit.Test.Api.NativTypes
{
    [Category("TUnit Controller")]
    [NotInParallel("NativeTypes")]
    public class NativeTypes : ApiTestBase
    {
        [Test]
        public Task Should_Be_Able_To_Fetch_Native_String_As_Well()
        {
            return Client.AssertGetAsync("api/v1/native-types/string", "String only");
        }

        [Test]
        public Task Should_Be_Able_To_Fetch_Native_Int_As_Well()
        {
            return Client.AssertGetAsync<int>("api/v1/native-types/int", "42");
        }
    }
}