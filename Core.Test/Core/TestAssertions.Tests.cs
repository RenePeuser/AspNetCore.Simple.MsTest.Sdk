using System.Net;
using System.Reflection;
using AspNetCore.Simple.MsTest.Sdk;

namespace Core.Test.Core
{
    /// <summary>
    ///     <c>TestAssertions</c> is the framework-neutral implementation behind the MSTest entry points
    ///     (<c>Assert.That.*</c>) and behind the neutral http code that asserts on its own.
    ///     What has to hold:
    ///     1. an entry point and the core report the very same text for the very same input - the report is
    ///     the value of the sdk, so a forwarder must never change it;
    ///     2. the core fails through the failure seam, not with a framework type of its own;
    ///     3. the neutral http route really reaches the core: a failing <c>AssertUrlExists</c> shows the core report.
    /// </summary>
    [TestClass]
    [TestCategory("MsTest TestAssertions")]
    public sealed class TestAssertionsTests
    {
        private static readonly Assembly TestAssembly = typeof(TestAssertionsTests).Assembly;

        // One line per failing call: the report names the line of the call, so entry point and core
        // have to be driven from the very same line to be comparable.
        private static void EntryPointIsTrue()
        {
            Assert.That.IsTrue(false, because: "probe", fix: "none", conditionName: "cond", callerFilePath: "f.cs", callerMemberName: "m", callerLineNumber: 7);
        }

        private static void CoreIsTrue()
        {
            TestAssertions.Instance.IsTrue(false, "probe", "none", "cond", "f.cs", "m", 7, TestAssembly);
        }

        private static void EntryPointIsFalse()
        {
            Assert.That.IsFalse(true, because: "probe", fix: "none", conditionName: "cond", callerFilePath: "f.cs", callerMemberName: "m", callerLineNumber: 7);
        }

        private static void CoreIsFalse()
        {
            TestAssertions.Instance.IsFalse(true, "probe", "none", "cond", "f.cs", "m", 7, TestAssembly);
        }

        private static void EntryPointAreEqual()
        {
            Assert.That.AreEqual(1, 2, because: "probe", fix: "none", expectedName: "one", actualName: "two", callerFilePath: "f.cs", callerMemberName: "m", callerLineNumber: 7);
        }

        private static void CoreAreEqual()
        {
            TestAssertions.Instance.AreEqual(1, 2, "probe", "none", "one", "two", "f.cs", "m", 7, TestAssembly);
        }

        private static void EntryPointIsNullOrWhiteSpace()
        {
            Assert.That.IsNullOrWhiteSpace("text", because: "probe", fix: "none", valueName: "value", callerFilePath: "f.cs", callerMemberName: "m", callerLineNumber: 7);
        }

        private static void CoreIsNullOrWhiteSpace()
        {
            TestAssertions.Instance.IsNullOrWhiteSpace("text", "probe", "none", "value", "f.cs", "m", 7, TestAssembly);
        }

        [TestMethod]
        public void IsTrue_EntryPointAndCore_ReportTheSameText()
        {
            AssertSameReport(EntryPointIsTrue, CoreIsTrue);
        }

        [TestMethod]
        public void IsFalse_EntryPointAndCore_ReportTheSameText()
        {
            AssertSameReport(EntryPointIsFalse, CoreIsFalse);
        }

        [TestMethod]
        public void AreEqual_EntryPointAndCore_ReportTheSameText()
        {
            AssertSameReport(EntryPointAreEqual, CoreAreEqual);
        }

        [TestMethod]
        public void IsNullOrWhiteSpace_EntryPointAndCore_ReportTheSameText()
        {
            AssertSameReport(EntryPointIsNullOrWhiteSpace, CoreIsNullOrWhiteSpace);
        }

        [TestMethod]
        public void Core_FailsThroughTheFailureSeam()
        {
            using var scope = Failure.UseFactory(message => new CoreProbeException(message));

            Assert.ThrowsExactly<CoreProbeException>(CoreIsTrue);
            Assert.ThrowsExactly<CoreProbeException>(CoreAreEqual);
        }

        [TestMethod]
        public async Task NeutralHttpRoute_AssertUrlExists_FailsWithTheCoreReport()
        {
            using var handler = new StatusHandler(HttpStatusCode.NotFound);
            using var client = new HttpClient(handler, disposeHandler: false)
            {
                BaseAddress = new Uri("http://localhost"),
            };

            var failure = await Assert.ThrowsExactlyAsync<AssertFailedException>(() => client.AssertUrlExistsAsync("api/not-there"));

            StringAssert.Contains(failure.Message, "CONDITION FAILED - EXPECTED TRUE");
            StringAssert.Contains(failure.Message, "api/not-there");
        }

        private static void AssertSameReport(Action entryPoint,
                                             Action core)
        {
            var viaEntryPoint = Assert.ThrowsExactly<AssertFailedException>(entryPoint);
            var viaCore = Assert.ThrowsExactly<AssertFailedException>(core);

            Assert.AreEqual(viaEntryPoint.Message, viaCore.Message);
        }

        private sealed class StatusHandler(HttpStatusCode statusCode) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
                                                                   CancellationToken cancellationToken)
            {
                return Task.FromResult(new HttpResponseMessage(statusCode));
            }
        }

#pragma warning disable CA1032 // Probe exception only needs the message constructor
        private sealed class CoreProbeException(string message) : Exception(message);
#pragma warning restore CA1032
    }
}
