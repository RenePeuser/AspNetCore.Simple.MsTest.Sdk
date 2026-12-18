using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Controllers.Api.Persons;
using TUnit.Assertions.Exceptions;

namespace Controllers.TUnit.Test.Api.Persons.V1.Query
{
    /// <summary>
    /// Per-assert <c>differenceFilter</c> tests for QUERY /api/v1/persons/search on the CONTROLLER stack.
    /// Uses the object-based Query overloads (added to close the Query.AsObjectResponse gap) incl. the
    /// differenceFilter-only twin.
    ///
    /// Controllers.TUnit.Test is ClassLevel-parallel → per-assert filter only, no static global filter.
    /// The assembly-wide <c>DifferenceFunc</c> already ignores <c>id</c>.
    /// </summary>
    [Category("TUnit Controller")]
    [NotInParallel("PersonQueryTestsDifferenceFilter")]
    public partial class PersonQueryTestsDifferenceFilter : ApiTestBase
    {
        private const string SearchUrl = "api/v1/persons/search";

        // Query {Name="Son", MinAge=50} returns exactly Person 1 (Son/Goku/99).
        private static Person[] ExpectedSonPersons(int age = 99,
                                                   string name = "Son")
        {
            return
            [
                new Person(Id: 1,
                           Name: name,
                           FirstName: "Goku",
                           Age: age,
                           Emails: ImmutableList.Create(new Email("alf@gmx.de", "GMX"),
                                                        new Email("abc@hotmail.de", "Microsoft")))
            ];
        }

        [Test]
        [Category("TUnit ObjectResponse")]
        [Category("TUnit QUERY")]
        [Category("TUnit DifferenceFilter")]
        public Task PerAssertFilter_Should_Ignore_Filtered_Difference()
        {
            var queryRequest = new
            {
                Name = "Son",
                MinAge = 50
            };

            return Client.AssertQueryAsync<IEnumerable<Person>>(SearchUrl,
                                                                queryRequest,
                                                                ExpectedSonPersons(age: 42),
                                                                differenceFunc: diffs => diffs,
                                                                differenceFilter: d => !d.MemberPath.Contains("age", StringComparison.OrdinalIgnoreCase));
        }

        [Test]
        [Category("TUnit ObjectResponse")]
        [Category("TUnit QUERY")]
        [Category("TUnit DifferenceFilter")]
        public async Task PerAssertFilter_Should_Not_Hide_Unrelated_Difference()
        {
            var queryRequest = new
            {
                Name = "Son",
                MinAge = 50
            };

            await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertQueryAsync<IEnumerable<Person>>(SearchUrl,
                                                                                                                           queryRequest,
                                                                                                                           ExpectedSonPersons(age: 42, name: "WrongName"),
                                                                                                                           differenceFunc: diffs => diffs,
                                                                                                                           differenceFilter: d => !d.MemberPath.Contains("age", StringComparison.OrdinalIgnoreCase)),
                                                                        because: "A per-assert differenceFilter may hide exactly what it names and nothing else. The name is wrong here for an unrelated reason and still has to fail - otherwise a single filter would quietly switch off the whole comparison and every later regression would go green.",
                                                                        fix: "Check that the filter predicate is evaluated per difference and only drops the ones it matches, instead of skipping the comparison as soon as a differenceFilter is present.")
                        .ConfigureAwait(false);
        }

        [Test]
        [Category("TUnit ObjectResponse")]
        [Category("TUnit QUERY")]
        [Category("TUnit DifferenceFilter")]
        public Task DifferenceFilterOnly_Twin_Should_Ignore_Filtered_Difference()
        {
            var queryRequest = new
            {
                Name = "Son",
                MinAge = 50
            };

            return Client.AssertQueryAsync<IEnumerable<Person>>(SearchUrl,
                                                                queryRequest,
                                                                ExpectedSonPersons(age: 42),
                                                                differenceFilter: d => !d.MemberPath.Contains("age", StringComparison.OrdinalIgnoreCase));
        }
    }
}