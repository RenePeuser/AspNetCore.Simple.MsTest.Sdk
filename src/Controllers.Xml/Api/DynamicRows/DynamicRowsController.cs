using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers.Xml.Api.DynamicRows
{
    /// <summary>
    /// An endpoint whose payload is not modelled by a dto but by a dictionary - the shape every api
    /// that returns database rows with dynamic columns ends up with. The keys are the column names,
    /// so they keep their own casing and are not touched by the property naming policy.
    /// </summary>
    [AllowAnonymous]
    [ApiVersion("1.0")]
    [Route("v{version:apiversion}/dynamic-rows")]
    public sealed class DynamicRowsController : ControllerBase
    {
        /// <summary>
        /// XmlSerializer cannot write a dictionary, so the body is written by hand - the column names are
        /// the element names and keep their own casing, exactly like the json keys of the json sample.
        /// </summary>
        [HttpGet]
        [Produces("application/xml")]
        [ProducesResponseType(typeof(DynamicRowsResponse), 200)]
        public ContentResult GetRows()
        {
            const string xml = """
                               <?xml version="1.0" encoding="utf-8"?>
                               <DynamicRowsResponse>
                                 <Page>
                                   <Items>
                                     <Item>
                                       <Transition>FC_TOP_GBS_SMO</Transition>
                                       <Comment>Volume increase ME</Comment>
                                       <Amount>30499.0</Amount>
                                     </Item>
                                   </Items>
                                   <TotalItems>1</TotalItems>
                                 </Page>
                               </DynamicRowsResponse>
                               """;

            return Content(xml, "application/xml; charset=utf-8");
        }
    }

    public sealed record DynamicRowsResponse
    {
        public required RowPage Page { get; init; }
    }

    public sealed record RowPage
    {
        public required IReadOnlyList<Dictionary<string, object?>> Items { get; init; }

        public int TotalItems { get; init; }
    }
}