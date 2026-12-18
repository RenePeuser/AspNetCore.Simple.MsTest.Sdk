using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using MinimalApi.Xml.Api.Persons.V1;
using TUnit.Assertions.Exceptions;

namespace MinimalApi.Xml.TUnit.Test.FluentBuilders
{
    /// <summary>
    /// Consumer tests for inputs a fluent chain used to accept silently while sending or checking something else:
    ///
    /// <list type="bullet">
    /// <item>A placeholder value with reserved characters was put into the url unencoded - <c>Son Goku &amp; Co</c>
    /// split the query.</item>
    /// <item>A parameter no placeholder takes (<c>$NAME$</c> vs. <c>"Name"</c>, or a placeholder inside
    /// <c>WithQueryParameter</c>, which sends its value literally) was never sent.</item>
    /// <item>A name carrying the <c>$</c> delimiter (<c>"$"</c>, <c>"$Name"</c>) named a token nothing contains.</item>
    /// <item>A blank body, a blank expected response and an empty <c>IgnorePaths()</c> were accepted - the blank
    /// expectation went green without comparing anything.</item>
    /// </list>
    ///
    /// Plus the behavior that stays and is pinned here: <c>Accepts(null)</c> sends the json <c>null</c>, and a typed
    /// <c>"{}"</c> expectation still compares. Every positive case is paired with a test that MUST fail.
    /// </summary>
    [Category("TUnit Minimal Api")]
    [Category("TUnit Fluent")]
    [Category("TUnit Builder")]
    public sealed class FluentParameterAndInputTests : ApiTestBase
    {
        private const string EchoQueryUrl = "api/v1/persons/echo-query";

        private const string EchoRequestUrl = "api/v1/persons/echo-request";

        private const string EchoHeaderUrl = "api/v1/persons/echo-header";

        private const string ProfileUrl = "api/v1/persons/1/profile";

        private const string Reserved = "Son Goku & Co+1/2?=#%";

        private const string ReservedEncoded = "Son%20Goku%20%26%20Co%2B1%2F2%3F%3D%23%25";

        private const string EncodingFix = "Check that the fluent builders pass fluentParameters: true and ParameterReplacer.ReplaceInUrl(url, encodeValues: true, …) URL-encodes every value.";

        private const string UnusedFix = "Check HttpClientAssertExtensions.EnsureEveryParameterIsUsed: a parameter whose placeholder is in neither url, body nor expected throws FluentUsageError.UnusedParameters (fluent chains only, not while recording).";

        private const string NameFix = "Check PlaceholderName.Wrap: a name carrying the delimiter anywhere but as a full wrap throws ArgumentException.";

        private const string BlankFix = "Check the Throw.IfNullOrWhiteSpace / Throw.IfNullOrEmpty guards in Accepts…, ExpectedResponse…, ExpectedHeaders… and IgnorePaths.";

        private static EchoQueryResponse Echo(string rawQuery,
                                              string key,
                                              params string[] values)
        {
            return new EchoQueryResponse(rawQuery, new Dictionary<string, string[]> { [key] = values });
        }

        private static PersonProfile Profile()
        {
            return new PersonProfile(Id: 1,
                                     Name: "Son Goku",
                                     Address: new ProfileAddress("Home", "Kame House 1", "12345"),
                                     Contacts: [new ProfileContact("Work", "goku@capsule.corp"),
                                                                    new ProfileContact("Private", "goku@kame.house")]);
        }

        // ============================================================
        // Placeholder values in the url are URL-encoded.
        // ============================================================

        [Test]
        public Task Url_Placeholder_Value_Should_Be_Encoded_And_Arrive_Unchanged()
        {
            return Client.AssertGet(EchoQueryUrl + "?name=$Name$")
                         .WithParameter("Name", Reserved)
                         .Produces<EchoQueryResponse>(HttpStatusCode.OK)
                         .ExpectedResponse(Echo("?name=" + ReservedEncoded, "name", Reserved))
                         .ExecuteAsync();
        }

        [Test]
        public async Task Url_Placeholder_Value_Expecting_The_Split_Query_Should_Fail()
        {
            // What the unencoded value did: '&' ends the value, '#' cuts off the rest.
            await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertGet(EchoQueryUrl + "?name=$Name$")
                                                                                    .WithParameter("Name", Reserved)
                                                                                    .Produces<EchoQueryResponse>(HttpStatusCode.OK)
                                                                                    .ExpectedResponse(Echo("?name=Son%20Goku%20&%20Co+1/2?=", "name", "Son Goku "))
                                                                                    .ExecuteAsync(),
                                                                        because: "The whole value arrives - expecting the split one has to fail, or the value still goes into the url unencoded.",
                                                                        fix: EncodingFix).ConfigureAwait(false);
        }

        // ============================================================
        // Every parameter has to be taken by a placeholder.
        // ============================================================

        [Test]
        public Task Parameter_Taken_By_The_Url_Should_Pass()
        {
            return Client.AssertGet(EchoQueryUrl + "?name=$Name$")
                         .WithParameter("Name", "Goku")
                         .Produces<EchoQueryResponse>(HttpStatusCode.OK)
                         .ExpectedResponse(Echo("?name=Goku", "name", "Goku"))
                         .ExecuteAsync();
        }

        [Test]
        public Task Parameter_Taken_By_The_Body_Should_Pass()
        {
            return Client.AssertPost(EchoRequestUrl)
                         .AcceptsFromJsonString(/*lang=json,strict*/ """{ "name": "$Name$" }""")
                         .WithParameter("Name", "Goku")
                         .Produces<EchoRequestResponse>(HttpStatusCode.OK)
                         .ExpectedResponse(new EchoRequestResponse("(absent)", "Goku"))
                         .ExecuteAsync();
        }

        [Test]
        public Task Parameter_Taken_By_The_Expected_Response_Only_Should_Pass()
        {
            return Client.AssertGet(EchoHeaderUrl)
                         .WithHeader("X-Correlation-Id", "abc")
                         .WithParameter("CorrelationId", "abc")
                         .Produces<EchoHeaderResponse>(HttpStatusCode.OK)
                         .ExpectedResponseFromJsonString(/*lang=json,strict*/ """{ "correlationId": "$CorrelationId$" }""")
                         .ExecuteAsync();
        }

        [Test]
        public async Task Parameter_Taken_By_The_Expected_Response_With_Another_Value_Should_Fail()
        {
            await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertGet(EchoHeaderUrl)
                                                                                    .WithHeader("X-Correlation-Id", "abc")
                                                                                    .WithParameter("CorrelationId", "other")
                                                                                    .Produces<EchoHeaderResponse>(HttpStatusCode.OK)
                                                                                    .ExpectedResponseFromJsonString(/*lang=json,strict*/ """{ "correlationId": "$CorrelationId$" }""")
                                                                                    .ExecuteAsync(),
                                                                        because: "The placeholder in the expected response IS used - its value has to be compared, not skipped.",
                                                                        fix: UnusedFix).ConfigureAwait(false);
        }

        [Test]
        public async Task Parameter_With_Other_Casing_Than_The_Placeholder_Should_Throw_With_Guidance()
        {
            var exception = await Assert.Expect.ThrowsExactlyAsync<ArgumentException>(() => Client.AssertGet(EchoQueryUrl + "?name=$NAME$")
                                                                                                 .WithParameter("Name", "Goku")
                                                                                                 .Produces(HttpStatusCode.OK)
                                                                                                 .ExecuteAsync(),
                                                                                     because: "Placeholders are case-sensitive - $Name$ is in no url, body or expected, so 'Goku' would never be sent.",
                                                                                     fix: UnusedFix).ConfigureAwait(false);

            AssertGuidance(exception.Message, "PLACEHOLDER PARAMETER NOT USED", "$Name$", "\"Goku\"", "case-sensitive");
        }

        [Test]
        public async Task Placeholder_Inside_A_Query_Value_Should_Throw_With_Guidance()
        {
            var exception = await Assert.Expect.ThrowsExactlyAsync<ArgumentException>(() => Client.AssertGet(EchoQueryUrl)
                                                                                                 .WithQueryParameter("name", "$Name$")
                                                                                                 .WithParameter("Name", "Goku")
                                                                                                 .Produces(HttpStatusCode.OK)
                                                                                                 .ExecuteAsync(),
                                                                                     because: "WithQueryParameter sends its value literally - the parameter fills nothing and 'Goku' would never be sent.",
                                                                                     fix: UnusedFix).ConfigureAwait(false);

            AssertGuidance(exception.Message, "PLACEHOLDER PARAMETER NOT USED", "WithQueryParameter", ".WithQueryParameter(\"name\", \"Goku\")");
        }

        [Test]
        public Task Query_Value_Should_Be_Sent_Literally()
        {
            return Client.AssertGet(EchoQueryUrl)
                         .WithQueryParameter("price", "$5")
                         .Produces<EchoQueryResponse>(HttpStatusCode.OK)
                         .ExpectedResponse(Echo("?price=%245", "price", "$5"))
                         .ExecuteAsync();
        }

        // ============================================================
        // Names are naked - the sdk owns the delimiter.
        // ============================================================

        [Test]
        [Arguments("$", DisplayName = "delimiter only")]
        [Arguments("$$", DisplayName = "empty wrap")]
        [Arguments("$Name", DisplayName = "half wrapped")]
        [Arguments("Na$me", DisplayName = "delimiter inside")]
        [Arguments("$Na$me$", DisplayName = "delimiter inside a wrap")]
        public void Name_With_The_Delimiter_Should_Throw(string name)
        {
            var exception = Assert.Expect.Throws<ArgumentException>(() => Client.AssertGet(EchoQueryUrl + "?name=$Name$").WithParameter(name, "Goku"),
                                                                  because: "A name carrying '$' wraps to a token no url, body or snapshot contains.",
                                                                  fix: NameFix);

            Assert.Expect.Contains(exception.Message,
                                 "WithParameter(\"Id\", 1)",
                                 because: "The message has to show the naked spelling.",
                                 fix: NameFix);
        }

        [Test]
        public Task Legacy_Wrapped_Name_Should_Still_Work()
        {
            return Client.AssertGet(EchoQueryUrl + "?name=$Name$")
                         .WithParameter("$Name$", "Goku")
                         .Produces<EchoQueryResponse>(HttpStatusCode.OK)
                         .ExpectedResponse(Echo("?name=Goku", "name", "Goku"))
                         .ExecuteAsync();
        }

        [Test]
        public async Task Legacy_Wrapped_Name_Expecting_Another_Value_Should_Fail()
        {
            await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertGet(EchoQueryUrl + "?name=$Name$")
                                                                                    .WithParameter("$Name$", "Goku")
                                                                                    .Produces<EchoQueryResponse>(HttpStatusCode.OK)
                                                                                    .ExpectedResponse(Echo("?name=Vegeta", "name", "Vegeta"))
                                                                                    .ExecuteAsync(),
                                                                        because: "The fully wrapped migration spelling fills $Name$ - expecting another value has to fail.",
                                                                        fix: NameFix).ConfigureAwait(false);
        }

        // ============================================================
        // Blank inputs are rejected.
        // ============================================================

        [Test]
        [Arguments("", DisplayName = "empty")]
        [Arguments("   ", DisplayName = "blank")]
        public void Blank_Body_Should_Throw(string body)
        {
            Assert.Expect.Throws<ArgumentException>(() => Client.AssertPost(EchoRequestUrl).AcceptsFromJsonString(body),
                                                  because: "A blank body is no body - the engine sent none while the line reads as if it set one.",
                                                  fix: BlankFix);

            Assert.Expect.Throws<ArgumentException>(() => Client.AssertPost(EchoRequestUrl).AcceptsFromEmbeddedJson(body),
                                                  because: "A blank file name names no file.",
                                                  fix: BlankFix);
        }

        [Test]
        [Arguments("", DisplayName = "empty")]
        [Arguments("   ", DisplayName = "blank")]
        public void Blank_Expected_Response_Should_Throw(string expected)
        {
            Assert.Expect.Throws<ArgumentException>(() => Client.AssertGet(ProfileUrl).Produces<PersonProfile>(HttpStatusCode.OK).ExpectedResponseFromJsonString(expected),
                                                  because: "A blank expectation compared nothing - the chain went green without looking at the response.",
                                                  fix: BlankFix);

            Assert.Expect.Throws<ArgumentException>(() => Client.AssertGet(ProfileUrl).Produces<PersonProfile>(HttpStatusCode.OK).ExpectedResponseFromEmbeddedJson(expected),
                                                  because: "A blank file name names no snapshot.",
                                                  fix: BlankFix);

            Assert.Expect.Throws<ArgumentException>(() => Client.AssertOptions(EchoRequestUrl).ExpectedHeadersFromJsonString(expected),
                                                  because: "A blank OPTIONS expectation is no expectation either.",
                                                  fix: BlankFix);

            Assert.Expect.Throws<ArgumentException>(() => Client.AssertOptions(EchoRequestUrl).ExpectedHeadersFromEmbeddedJson(expected),
                                                  because: "A blank file name names no file.",
                                                  fix: BlankFix);
        }

        [Test]
        public void Empty_Ignore_Paths_Should_Throw()
        {
            Assert.Expect.Throws<ArgumentException>(() => Client.AssertGet(ProfileUrl).Produces<PersonProfile>(HttpStatusCode.OK).ExpectedResponse(Profile()).IgnorePaths(),
                                                  because: "IgnorePaths() without a path ignores nothing - a leftover would read as if it ignored something.",
                                                  fix: BlankFix);

            Assert.Expect.Throws<ArgumentException>(() => Client.AssertGet(ProfileUrl).Produces<PersonProfile>(HttpStatusCode.OK).ExpectedResponse(Profile()).IgnorePaths(null!),
                                                  because: "null is no path list.",
                                                  fix: BlankFix);
        }

        [Test]
        public Task Real_Expected_Response_Should_Still_Pass()
        {
            return Client.AssertGet(ProfileUrl)
                         .Produces<PersonProfile>(HttpStatusCode.OK)
                         .ExpectedResponse(Profile())
                         .IgnorePaths("contacts[*].type")
                         .ExecuteAsync();
        }

        // ============================================================
        // Pinned behavior that stays.
        // ============================================================

        [Test]
        public Task Accepts_Null_Should_Send_The_Json_Null()
        {
            // The sample api maps the missing body (BadHttpRequestException) to 500 - what matters is that "null" went out.
            return Client.AssertPost(EchoRequestUrl)
                         .Accepts<EchoRequestBody?>(null)
                         .Produces(HttpStatusCode.InternalServerError)
                         .ExecuteAsync();
        }

        [Test]
        public async Task Accepts_Null_Expecting_Success_Should_Fail_And_Show_The_Null_Body()
        {
            var exception = await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertPost(EchoRequestUrl)
                                                                                                    .Accepts<EchoRequestBody?>(null)
                                                                                                    .Produces(HttpStatusCode.OK)
                                                                                                    .ExecuteAsync(),
                                                                                        because: "A null body is no person - the endpoint cannot answer 200.",
                                                                                        fix: "Check HttpRequestBuilder.Accepts<T>: null is serialized to the json null and sent as the body.").ConfigureAwait(false);

            // XML api: XML has no null document - the json null goes out as the nil root element
            Assert.Expect.Contains(exception.Message,
                                 "nil=\"true\"",
                                 because: "The curl in the failure output proves the null was sent - as XML's nil root element.",
                                 fix: "Check HttpRequestBuilder.Accepts<T> and XmlRequestBodyResolver.");
        }

        [Test]
        public async Task Typed_Empty_Object_Expectation_Should_Still_Compare()
        {
            // "{}" switches the engine to its C# generator mode for recording - the comparison must run anyway.
            await Assert.Expect.ThrowsExactlyAsync<AssertionException>(() => Client.AssertGet(ProfileUrl)
                                                                                    .Produces<PersonProfile>(HttpStatusCode.OK)
                                                                                    .ExpectedResponseFromJsonString("{}")
                                                                                    .ExecuteAsync(),
                                                                        because: "The profile has properties - an empty expectation has to fail, not go green.",
                                                                        fix: "Check AssertService: IsEmptyAnonymousObjectForCodeGeneration only chooses the write mode, the differences still fail the test.").ConfigureAwait(false);
        }

        private static void AssertGuidance(string message,
                                           params string[] expectedParts)
        {
            foreach (var part in expectedParts)
            {
                Assert.Expect.Contains(message,
                                     part,
                                     because: "The usage error has to say which parameter is unused, with its value, why and how to fix it.",
                                     fix: "Check FluentUsageError.UnusedParameters.");
            }

            foreach (var section in new[] { "What Happened", "Why This Fails", "How To Fix", "Test Information" })
            {
                Assert.Expect.Contains(message,
                                     section,
                                     because: "Every usage error carries the same sections as the sdk's assertion output.",
                                     fix: "Check FluentUsageError.Build.");
            }
        }
    }
}