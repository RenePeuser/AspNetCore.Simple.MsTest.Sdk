using AspNetCore.Simple.MsTest.Sdk;
using System;
using Newtonsoft.Json.Linq;

namespace Core.Test.Core
{
    /// <summary>
    /// The core asserts (<c>Assert.That.AreEqual</c> and friends) honour <see cref="OutputMode"/>:
    /// Ai renders the failure as structured JSON (because / fix included), Hybrid renders both.
    /// Tests swap the global settings, so they must not run in parallel.
    /// </summary>
    [TestClass]
    [DoNotParallelize]
    [TestCategory("MsTest AiOutputMode")]
    public sealed class AssertThatAiOutputModeTests
    {
        [TestMethod]
        public void AreEqual_InAiMode_FailsWithStructuredJsonIncludingBecauseAndFix()
        {
            using var _ = GlobalTestSdkSettings.Use(s => s.OutputMode = OutputMode.Ai);

            var ex = Assert.ThrowsExactly<AssertFailedException>(() =>
                Assert.That.AreEqual(expected: "Goku", actual: "Vegeta",
                                     because: "User name must match the database",
                                     fix: "Verify GetUserName returns the right user"));

            var json = JObject.Parse(ex.Message);

            Assert.That.AreEqual("EQUALITY_FAILED_VALUES_NOT_EQUAL", (string?)json["errorCode"], because: "stable machine readable code", fix: "see ToErrorCode");
            Assert.That.AreEqual("User name must match the database", (string?)json["because"], because: "because is passed through", fix: "see AssertReport");
            Assert.That.AreEqual("Verify GetUserName returns the right user", (string?)json["suggestedFix"], because: "fix is passed through", fix: "see AssertReport");
            Assert.IsTrue(((JArray)json["details"]!).Any(l => ((string?)l)!.Contains("\"Vegeta\"")), "details carry the actual value");
            Assert.IsFalse(ex.Message.Contains("Test Information"), "no human sections in Ai mode");
        }

        [TestMethod]
        public void AreEqual_InHybridMode_ContainsHumanAndJsonOutput()
        {
            using var _ = GlobalTestSdkSettings.Use(s => s.OutputMode = OutputMode.Hybrid);

            var ex = Assert.ThrowsExactly<AssertFailedException>(() =>
                Assert.That.AreEqual(expected: 1, actual: 2, because: "numbers must match", fix: "fix the number"));

            Assert.IsTrue(ex.Message.Contains("Test Information"), "human part present");
            Assert.IsTrue(ex.Message.Contains("===== AI OUTPUT (JSON) ====="), "json part present");
            Assert.IsTrue(ex.Message.Contains("\"errorCode\""), "json carries the error code");
        }

        [TestMethod]
        public void AreEqual_InHumanMode_StaysHuman()
        {
            using var _ = GlobalTestSdkSettings.Use(s => s.OutputMode = OutputMode.Human);

            var ex = Assert.ThrowsExactly<AssertFailedException>(() =>
                Assert.That.AreEqual(expected: 1, actual: 2, because: "numbers must match", fix: "fix the number"));

            Assert.IsTrue(ex.Message.Contains("Test Information"));
            Assert.IsFalse(ex.Message.Contains("\"errorCode\""));
        }

        // ------------------------------------------------------------------
        // Failures written freehand (error handlers, usage errors, Fail) pass the one gate in Failure.Create
        // ------------------------------------------------------------------

        [TestMethod]
        public void FreehandHandlerFailure_InAiMode_FailsWithStructuredJson()
        {
            using var _ = GlobalTestSdkSettings.Use(s => s.OutputMode = OutputMode.Ai);

            var ex = Assert.ThrowsExactly<AssertFailedException>(() =>
                Assert.That.ObjectsAreEqual(new Throwing(null), new Throwing(new InvalidOperationException("something nobody planned for"))));

            var json = JObject.Parse(ex.Message);

            Assert.That.IsFalse(string.IsNullOrWhiteSpace((string?)json["errorCode"]), because: "the freehand handler text is converted to the structured form", fix: "see FailureOutputConverter");
            Assert.That.IsTrue(((JArray)json["sections"]!).Count > 0, because: "the titled sections of the handler become json sections", fix: "see FailureOutputConverter.ToJson");
            Assert.IsTrue(ex.Message.Contains("something nobody planned for"), "the cause is kept");
            Assert.That.IsNotNull((string?)json["method"], because: "the test location is hoisted to the top level", fix: "see FailureOutputConverter.ToJson");
            Assert.IsFalse(ex.Message.Contains("═"), "no human banner in Ai mode");
        }

        [TestMethod]
        public void FreehandHandlerFailure_InHybridMode_ContainsHumanAndJsonOutput()
        {
            using var _ = GlobalTestSdkSettings.Use(s => s.OutputMode = OutputMode.Hybrid);

            var ex = Assert.ThrowsExactly<AssertFailedException>(() =>
                Assert.That.ObjectsAreEqual(new Throwing(null), new Throwing(new InvalidOperationException("something nobody planned for"))));

            Assert.IsTrue(ex.Message.Contains("══════"), "human part present");
            Assert.IsTrue(ex.Message.Contains("===== AI OUTPUT (JSON) ====="), "json part present");
            Assert.IsTrue(ex.Message.Contains("\"errorCode\""), "json carries the error code");
        }

        [TestMethod]
        public void FreehandHandlerFailure_InHumanMode_StaysHuman()
        {
            using var _ = GlobalTestSdkSettings.Use(s => s.OutputMode = OutputMode.Human);

            var ex = Assert.ThrowsExactly<AssertFailedException>(() =>
                Assert.That.ObjectsAreEqual(new Throwing(null), new Throwing(new InvalidOperationException("something nobody planned for"))));

            Assert.IsTrue(ex.Message.Contains("══════"));
            Assert.IsFalse(ex.Message.Contains("\"errorCode\""));
        }

        // ------------------------------------------------------------------
        // Failures raised BEFORE the assert runs (file localizer, json extension check) are assertion
        // failures too - not a raw InvalidOperationException - and honour the mode. Core.Test embeds no
        // resources, so a snapshot reference is rejected right there.
        // ------------------------------------------------------------------

        [TestMethod]
        public void PreparationFailure_InHumanMode_IsAnAssertionFailure()
        {
            using var _ = GlobalTestSdkSettings.Use(s => s.OutputMode = OutputMode.Human);

            var ex = Assert.ThrowsExactly<AssertFailedException>(() =>
                Assert.That.ObjectsAreEqual("Responses.NoResourcesInThisAssembly.json", new { Name = "Goku" }));

            Assert.IsTrue(ex.Message.Contains("contains no embedded resources"));
        }

        [TestMethod]
        public void PreparationFailure_InAiMode_FailsWithStructuredJson()
        {
            using var _ = GlobalTestSdkSettings.Use(s => s.OutputMode = OutputMode.Ai);

            var ex = Assert.ThrowsExactly<AssertFailedException>(() =>
                Assert.That.ObjectsAreEqual("Responses.NoResourcesInThisAssembly.json", new { Name = "Goku" }));

            var json = JObject.Parse(ex.Message);

            Assert.IsTrue(((string?)json["message"] ?? ex.Message).Contains("contains no embedded resources"), "the cause is kept");
            Assert.IsFalse(string.IsNullOrWhiteSpace((string?)json["errorCode"]), "machine readable code");
        }

        /// <summary>Throws the given exception the moment the sdk serializes it.</summary>
        private sealed class Throwing(Exception? exception)
        {
            public string Value => exception is null ? "fine" : throw exception;
        }
    }
}
