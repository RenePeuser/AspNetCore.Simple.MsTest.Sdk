using System.Net;
using System.Threading.Tasks;
using Controllers.Xml.Api.Persons;
using Controllers.Xml.Test.Api.Persons.V1.Shared;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Controllers.Xml.Test.Api.Persons.V1.Update
{
    /// <summary>
    /// Fluent API tests for PUT/PATCH /api/v1/persons endpoint (Endpoint-Stil: chain ends in ExecuteAsync).
    /// </summary>
    public partial class PersonUpdateTests
    {
        // ============================================================
        // PATCH
        // ============================================================

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest PATCH")]
        public Task Fluent_Should_Patch_Person()
        {
            return Client.AssertPatch("api/v1/persons")
                         .AcceptsFromEmbeddedJson("UpdatePerson.xml")
                         .Produces<Person>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("UpdatePerson.xml")
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest PATCH")]
        public Task Fluent_Should_Patch_Person_Ignore_Id()
        {
            return Client.AssertPatch("api/v1/persons")
                         .AcceptsFromEmbeddedJson("UpdatePerson.xml")
                         .Produces<Person>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("UpdatePerson.xml")
                         .FilterDifferences(TestHelpers.IgnoreIdDifferences)
                         .ExecuteAsync();
        }

        // ============================================================
        // PUT
        // ============================================================

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest PUT")]
        public Task Fluent_Should_Put_Person()
        {
            return Client.AssertPut("api/v1/persons")
                         .AcceptsFromEmbeddedJson("UpdatePerson.xml")
                         .Produces<Person>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("UpdatePersonNew.xml")
                         .ExecuteAsync();
        }

        [TestMethod]
        [TestCategory("MsTest Fluent")]
        [TestCategory("MsTest PUT")]
        public Task Fluent_Should_Put_Person_Ignore_Id()
        {
            return Client.AssertPut("api/v1/persons")
                         .AcceptsFromEmbeddedJson("UpdatePerson.xml")
                         .Produces<Person>(HttpStatusCode.OK)
                         .ExpectedResponseFromEmbeddedJson("UpdatePersonNew.xml")
                         .FilterDifferences(TestHelpers.IgnoreIdDifferences)
                         .ExecuteAsync();
        }
    }
}