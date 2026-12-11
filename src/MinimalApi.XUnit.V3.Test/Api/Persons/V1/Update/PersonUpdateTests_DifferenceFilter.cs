using System;
using System.Collections.Immutable;
using System.Threading.Tasks;
using MinimalApi.Api.Persons.V1;
using Xunit;
using Xunit.Sdk;

namespace MinimalApi.XUnit.V3.Test.Api.Persons.V1.Update
{
    /// <summary>
    /// Tests for the per-assert <c>differenceFilter</c> predicate on PUT and PATCH /api/v1/persons.
    /// Both endpoints echo the sent person back (200 OK), so a deliberately wrong field in the
    /// expected object is only tolerated when the filter drops it.
    /// </summary>
    [Trait("XUnit Minimal Api", "")]
    public partial class PersonUpdateTestsDifferenceFilter : ApiTestBase
    {
        private static Person PersonToUpdate()
        {
            return new Person(Id: 1,
                              Name: "Son",
                              FirstName: "Goku Updated",
                              Age: 100,
                              Emails: ImmutableList<Email>.Empty);
        }

        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit PUT", "")]
        [Trait("XUnit DifferenceFilter", "")]
        public Task Put_PerAssertFilter_Should_Ignore_Filtered_Difference()
        {
            var personToUpdate = PersonToUpdate();

            // Expected age is wrong (1 vs 100) - the per-assert filter drops the age difference.
            var expectedPerson = personToUpdate with { Age = 1 };

            return Client.AssertPutAsync("api/v1/persons",
                                         personToUpdate,
                                         expectedPerson,
                                         differenceFunc: diffs => diffs,
                                         differenceFilter: d => !d.MemberPath.Contains("age", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit PUT", "")]
        [Trait("XUnit DifferenceFilter", "")]
        public async Task Put_PerAssertFilter_Should_Not_Hide_Unrelated_Difference()
        {
            var personToUpdate = PersonToUpdate();

            // FirstName is wrong; the filter only ignores age, so this difference must still fail.
            var expectedPerson = personToUpdate with { FirstName = "WrongName" };

            await Assert.That.ThrowsExactlyAsync<XunitException>(() => Client.AssertPutAsync("api/v1/persons",
                                                                                                    personToUpdate,
                                                                                                    expectedPerson,
                                                                                                    differenceFunc: diffs => diffs,
                                                                                                    differenceFilter: d => !d.MemberPath.Contains("age", StringComparison.OrdinalIgnoreCase)),
                                                                        because: "A per-assert differenceFilter may hide exactly what it names and nothing else. The unrelated difference in this test has to keep failing - otherwise a single filter would quietly switch off the whole comparison and every later regression would go green.",
                                                                        fix: "Check that the filter predicate is evaluated per difference and only drops the ones it matches, instead of skipping the comparison as soon as a differenceFilter is present.")
                        .ConfigureAwait(false);
        }

        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit PATCH", "")]
        [Trait("XUnit DifferenceFilter", "")]
        public Task Patch_PerAssertFilter_Should_Ignore_Filtered_Difference()
        {
            var personToPatch = PersonToUpdate();

            // Expected age is wrong (1 vs 100) - the per-assert filter drops the age difference.
            var expectedPerson = personToPatch with { Age = 1 };

            return Client.AssertPatchAsync("api/v1/persons",
                                           personToPatch,
                                           expectedPerson,
                                           differenceFunc: diffs => diffs,
                                           differenceFilter: d => !d.MemberPath.Contains("age", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        [Trait("XUnit ObjectResponse", "")]
        [Trait("XUnit PATCH", "")]
        [Trait("XUnit DifferenceFilter", "")]
        public async Task Patch_PerAssertFilter_Should_Not_Hide_Unrelated_Difference()
        {
            var personToPatch = PersonToUpdate();

            // FirstName is wrong; the filter only ignores age, so this difference must still fail.
            var expectedPerson = personToPatch with { FirstName = "WrongName" };

            await Assert.That.ThrowsExactlyAsync<XunitException>(() => Client.AssertPatchAsync("api/v1/persons",
                                                                                                      personToPatch,
                                                                                                      expectedPerson,
                                                                                                      differenceFunc: diffs => diffs,
                                                                                                      differenceFilter: d => !d.MemberPath.Contains("age", StringComparison.OrdinalIgnoreCase)),
                                                                        because: "A per-assert differenceFilter may hide exactly what it names and nothing else. The unrelated difference in this test has to keep failing - otherwise a single filter would quietly switch off the whole comparison and every later regression would go green.",
                                                                        fix: "Check that the filter predicate is evaluated per difference and only drops the ones it matches, instead of skipping the comparison as soon as a differenceFilter is present.")
                        .ConfigureAwait(false);
        }
    }
}