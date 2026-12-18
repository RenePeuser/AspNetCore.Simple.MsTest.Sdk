using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers.Xml.Api.NativTypes
{
    [AllowAnonymous]
    [ApiVersion("1.0")]
    [Route("v{version:apiversion}/native-types")]
    public class NativeTypeController : ControllerBase
    {
        [HttpGet("string")]
        [Produces("application/xml")]
        [ProducesResponseType(typeof(string), 200)]
        public IActionResult GetString()
        {
            return Ok("String only");
        }

        [HttpGet("int")]
        [Produces("application/xml")]
        [ProducesResponseType(typeof(int), 200)]
        public IActionResult GetInt()
        {
            return Ok(42);
        }
    }
}