using System.Net;
using System.Reflection;
using AspNetCore.Simple.MsTest.Sdk;

namespace Core.Test.Core
{
    /// <summary>
    ///     The failure seam is the only place that decides which exception reports a failed assertion.
    ///     What has to hold, driven through real asserts and a real HTTP call instead of the seam alone:
    ///     1. every assert reports through the seam - a replaced factory changes the type, never the message;
    ///     2. the places that let an assertion failure pass (the catch in the http route and in
    ///     <c>ObjectsAreEqual</c>) recognise the replaced type - otherwise the generic handler wraps the failure
    ///     a second time and the rendered report is destroyed;
    ///     3. a replaced factory is scoped to the async flow, because the tests of one run execute in parallel.
    /// </summary>
    [TestClass]
    [TestCategory("MsTest FailureSeam")]
    public sealed class FailureSeamTests
    {
        private const string FailingStatusMessage = "failing";

        // ============================================================
        // The seam itself
        // ============================================================

        [TestMethod]
        public void Create_WithDefaultFactory_ReturnsAssertFailedException()
        {
            var exception = Failure.Create("rendered message");

            Assert.IsInstanceOfType<AssertFailedException>(exception);
            Assert.AreEqual("rendered message", exception.Message);
        }

        [TestMethod]
        public void IsFailure_RecognisesAssertionFailuresOnly()
        {
            Assert.IsTrue(Failure.IsFailure(new AssertFailedException("x")));
            Assert.IsFalse(Failure.IsFailure(new InvalidOperationException("x")));
            Assert.Throws<ArgumentNullException>(() => Failure.IsFailure(null!));
        }

        [TestMethod]
        public void UseFactory_ReplacesTheException_AndRestoresTheDefaultOnDispose()
        {
            using (Failure.UseFactory(message => new SeamProbeException(message)))
            {
                var replaced = Failure.Create("probe");

                Assert.IsInstanceOfType<SeamProbeException>(replaced);
                Assert.IsTrue(Failure.IsFailure(replaced), "An exception created by a replaced factory must still count as a failure.");
            }

            Assert.IsInstanceOfType<AssertFailedException>(Failure.Create("after"));
        }

        [TestMethod]
        public async Task UseFactory_IsScopedPerAsyncFlow()
        {
            var bothSet = new TaskCompletionSource();
            var setCount = 0;

            async Task<Exception> CreateUnder(Func<string, Exception> factory)
            {
                using (Failure.UseFactory(factory))
                {
                    if (Interlocked.Increment(ref setCount) == 2)
                    {
                        bothSet.SetResult();
                    }

                    await bothSet.Task.ConfigureAwait(false);

                    return Failure.Create("scoped");
                }
            }

            var first = CreateUnder(message => new SeamProbeException(message));
            var second = CreateUnder(message => new OtherSeamProbeException(message));

            var results = await Task.WhenAll(first, second);

            Assert.IsInstanceOfType<SeamProbeException>(results[0]);
            Assert.IsInstanceOfType<OtherSeamProbeException>(results[1]);
        }

        // ============================================================
        // Finding the adapter of the test framework
        // ============================================================

        private static readonly Assembly MsTestAssembly = typeof(AssertThat).Assembly;

        [TestMethod]
        public void ResolveAdapter_FindsTheAdapterAmongTheLoadedAssemblies()
        {
            var adapter = Failure.ResolveAdapter([MsTestAssembly], _ => throw new InvalidOperationException("must not load, the assembly is already there"));

            Assert.IsInstanceOfType<AssertFailedException>(adapter.CreateFailure("m"));
        }

        [TestMethod]
        public void ResolveAdapter_LoadsThePackageByName_WhenTheTestOnlyTouchedTheCore()
        {
            // The case that makes a [ModuleInitializer] registration unsafe: a test that only uses the http api
            // of the core never loads the package assembly by itself. The core has to go and get it.
            var requested = new List<string>();

            var adapter = Failure.ResolveAdapter([typeof(Failure).Assembly],
                                                 name =>
                                                 {
                                                     requested.Add(name);

                                                     return name == "AspNetCore.Simple.MsTest.Sdk" ? MsTestAssembly : null;
                                                 });

            Assert.IsInstanceOfType<AssertFailedException>(adapter.CreateFailure("m"));
            CollectionAssert.AreEqual(new[] { "AspNetCore.Simple.MsTest.Sdk" }, requested);
        }

        [TestMethod]
        public void ResolveAdapter_WithoutAnyFrameworkPackage_FallsBackToTheNeutralFailure()
        {
            var adapter = Failure.ResolveAdapter([], _ => null);

            var failure = adapter.CreateFailure("m");

            Assert.IsInstanceOfType<TestFailureException>(failure);
            Assert.IsTrue(adapter.IsFailure(failure));
            Assert.IsFalse(adapter.IsFailure(new InvalidOperationException()));
        }

        // ============================================================
        // Real asserts report through the seam
        // ============================================================

        [TestMethod]
        public void FailingAssert_WithReplacedFactory_ThrowsTheReplacedType_WithTheIdenticalMessage()
        {
            var defaultFailure = Assert.ThrowsExactly<AssertFailedException>(FailingIsTrue);

            using var scope = Failure.UseFactory(message => new SeamProbeException(message));

            var replacedFailure = Assert.ThrowsExactly<SeamProbeException>(FailingIsTrue);

            Assert.AreEqual(defaultFailure.Message, replacedFailure.Message);
        }

        // ============================================================
        // The catches that let a failure pass
        // ============================================================

        [TestMethod]
        public void ObjectsAreEqual_Failure_PassesTheReplacedExceptionThroughUntouched()
        {
            var defaultFailure = Assert.ThrowsExactly<AssertFailedException>(FailingObjectsAreEqual);

            using var scope = Failure.UseFactory(message => new SeamProbeException(message));

            var replacedFailure = Assert.ThrowsExactly<SeamProbeException>(FailingObjectsAreEqual);

            // A catch that does not know the replaced type hands the failure to the generic handler,
            // which renders a second, different report: same type, other message.
            Assert.AreEqual(defaultFailure.Message, replacedFailure.Message);
        }

        [TestMethod]
        public async Task HttpRoute_Failure_PassesTheReplacedExceptionThroughUntouched()
        {
            var defaultFailure = await Assert.ThrowsExactlyAsync<AssertFailedException>(FailingHttpCall);

            using var scope = Failure.UseFactory(message => new SeamProbeException(message));

            var replacedFailure = await Assert.ThrowsExactlyAsync<SeamProbeException>(FailingHttpCall);

            Assert.AreEqual(defaultFailure.Message, replacedFailure.Message);
        }

        // One line per failing call: the rendered report names the line of the call, so the default
        // run and the replaced run have to come from the very same line to be comparable.
        private static void FailingIsTrue()
        {
            Assert.That.IsTrue(false, because: "the seam probe", fix: "none, expected to fail");
        }

        private static void FailingObjectsAreEqual()
        {
            Assert.That.ObjectsAreEqual(expectedObject: "expected", currentObject: "current");
        }

        private static async Task FailingHttpCall()
        {
            using var handler = new StatusHandler(HttpStatusCode.NotFound);
            using var client = new HttpClient(handler, disposeHandler: false)
            {
                BaseAddress = new Uri("http://localhost"),
            };

            await client.AssertGetAsync<string>("api/seam-probe", skipEndpointValidation: true);
        }

        private sealed class StatusHandler(HttpStatusCode statusCode) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
                                                                   CancellationToken cancellationToken)
            {
                return Task.FromResult(new HttpResponseMessage(statusCode)
                {
                    Content = new StringContent(FailingStatusMessage),
                });
            }
        }

#pragma warning disable CA1032 // Probe exceptions only need the message constructor
        private sealed class SeamProbeException(string message) : Exception(message);

        private sealed class OtherSeamProbeException(string message) : Exception(message);
#pragma warning restore CA1032
    }
}
