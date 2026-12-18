using System;
using System.Threading.Tasks;
using Controllers.Xml.Api.Persons;
using TUnit.Assertions.Exceptions;

namespace Controllers.Xml.TUnit.Test.Api.Persons.V1.Delete
{
    /// <summary>
    /// Per-assert <c>differenceFilter</c> tests for DELETE /api/v1/persons/1/with-response on the
    /// CONTROLLER stack. Uses the filter-only twin <c>AssertDeleteAsync&lt;T&gt;(url, expectedResult,
    /// differenceFilter)</c> (DELETE has no object+filter overload, so expected is JSON).
    ///
    /// Controllers.Xml.TUnit.Test is ClassLevel-parallel → per-assert filter only, no static global filter.
    /// The dynamic <c>deletedAt</c> timestamp is omitted from the expected JSON.
    /// </summary>
    [Category("TUnit Controller")]
    [NotInParallel("PersonDeleteTestsDifferenceFilter")]
    public partial class PersonDeleteTestsDifferenceFilter : ApiTestBase
    {
        private const string DeleteUrl = "api/v1/persons/1/with-response";

        [Test]
        [Category("TUnit ObjectResponse")]
        [Category("TUnit DELETE")]
        [Category("TUnit DifferenceFilter")]
        public Task PerAssertFilter_Should_Ignore_Filtered_Difference()
        {
            // firstName is intentionally wrong; the filter drops firstName differences.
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

        [Test]
        [Category("TUnit ObjectResponse")]
        [Category("TUnit DELETE")]
        [Category("TUnit DifferenceFilter")]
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

            await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertDeleteAsync<DeletePersonResponse>(DeleteUrl,
                                                                                                                             expectedResponse,
                                                                                                                             differenceFilter: d => !d.MemberPath.Contains("firstName", StringComparison.OrdinalIgnoreCase)),
                                                                        because: "A per-assert differenceFilter may hide exactly what it names and nothing else. The name is wrong here for an unrelated reason and still has to fail - otherwise a single filter would quietly switch off the whole comparison and every later regression would go green.",
                                                                        fix: "Check that the filter predicate is evaluated per difference and only drops the ones it matches, instead of skipping the comparison as soon as a differenceFilter is present.")
                        .ConfigureAwait(false);
        }

        [Test]
        [Category("TUnit ObjectResponse")]
        [Category("TUnit DELETE")]
        [Category("TUnit DifferenceFilter")]
        public Task PerAssertFilter_That_Ignores_Everything_Should_Pass()
        {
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