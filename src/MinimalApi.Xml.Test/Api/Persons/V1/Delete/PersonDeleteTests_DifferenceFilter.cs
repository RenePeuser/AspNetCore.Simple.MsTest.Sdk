using System;
using System.Threading.Tasks;
using AspNetCore.Simple.MsTest.Sdk;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MinimalApi.Xml.Api.Persons.V1;

namespace MinimalApi.Xml.Test.Api.Persons.V1.Delete
{
    /// <summary>
    /// Tests for the per-assert <c>differenceFilter</c> predicate on DELETE /api/v1/persons/1/with-response.
    /// The endpoint returns the deleted person (200 OK) with a dynamic <c>DeletedAt</c> timestamp, so a
    /// deliberately wrong field in the expected JSON is only tolerated when the filter drops it.
    ///
    /// Exercises the filter-only twin overload
    /// <c>AssertDeleteAsync&lt;T&gt;(url, expectedResult, differenceFilter)</c> — the only filter path DELETE
    /// exposes (DELETE has no object-based expected overload with a filter, so the expected value is JSON).
    ///
    /// Note: the assembly-wide <see cref="TestSdkSettings.DifferenceFunc"/> is set to
    /// <c>IgnoreIdDifferences</c> in <see cref="ApiTestBase"/>, which already drops <c>id</c> and
    /// <c>deletedAt</c> differences before the filter runs.
    /// </summary>
    [TestClass]
    [TestCategory("MsTest Minimal Api")]
    public partial class PersonDeleteTestsDifferenceFilter : ApiTestBase
    {
        private const string DeleteUrl = "api/v1/persons/1/with-response";

        [TestMethod]
        [TestCategory("MsTest ObjectResponse")]
        [TestCategory("MsTest DELETE")]
        [TestCategory("MsTest DifferenceFilter")]
        public Task PerAssertFilter_Should_Ignore_Filtered_Difference()
        {
            // firstName is intentionally wrong ("Wrong" vs "Goku"); the filter drops firstName differences.
            var expectedResponse = /*lang=json,strict*/ """
                                                        {
                                                            "id": 1,
                                                            "name": "Son",
                                                            "firstName": "Wrong",
                                                            "deleted": true
                                                        }
                                                        """;

            return Client.AssertDeleteAsync<DeletePersonResponse>(DeleteUrl,
                                                                  expectedResponse,
                                                                  differenceFilter: d => !d.MemberPath.Contains("firstName", StringComparison.OrdinalIgnoreCase));
        }

        [TestMethod]
        [TestCategory("MsTest ObjectResponse")]
        [TestCategory("MsTest DELETE")]
        [TestCategory("MsTest DifferenceFilter")]
        public async Task PerAssertFilter_Should_Not_Hide_Unrelated_Difference()
        {
            // name is wrong; the filter only ignores firstName, so the name difference must still fail.
            var expectedResponse = /*lang=json,strict*/ """
                                                        {
                                                            "id": 1,
                                                            "name": "WrongName",
                                                            "firstName": "Wrong",
                                                            "deleted": true
                                                        }
                                                        """;

            await Assert.That.ThrowsExactlyAsync<AssertFailedException>(() => Client.AssertDeleteAsync<DeletePersonResponse>(DeleteUrl,
                                                                                                                             expectedResponse,
                                                                                                                             differenceFilter: d => !d.MemberPath.Contains("firstName", StringComparison.OrdinalIgnoreCase)),
                                                                        because: "A per-assert differenceFilter may hide exactly what it names and nothing else. The unrelated difference in this test has to keep failing - otherwise a single filter would quietly switch off the whole comparison and every later regression would go green.",
                                                                        fix: "Check that the filter predicate is evaluated per difference and only drops the ones it matches, instead of skipping the comparison as soon as a differenceFilter is present.")
                        .ConfigureAwait(false);
        }

        [TestMethod]
        [TestCategory("MsTest ObjectResponse")]
        [TestCategory("MsTest DELETE")]
        [TestCategory("MsTest DifferenceFilter")]
        public Task PerAssertFilter_That_Ignores_Everything_Should_Pass()
        {
            // Every field differs, but a filter that keeps nothing makes the assert pass.
            var expectedResponse = /*lang=json,strict*/ """
                                                        {
                                                            "id": 999,
                                                            "name": "Totally",
                                                            "firstName": "Different",
                                                            "deleted": false
                                                        }
                                                        """;

            return Client.AssertDeleteAsync<DeletePersonResponse>(DeleteUrl,
                                                                  expectedResponse,
                                                                  differenceFilter: _ => false);
        }
    }
}