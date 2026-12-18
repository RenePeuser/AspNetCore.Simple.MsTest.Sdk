using System;
using System.Threading;
using TUnit.Assertions.Exceptions;

namespace MinimalApi.Xml.TUnit.Test
{
    /// <summary>
    /// <see cref="SnapshotRetryAttribute"/> retries only while snapshots are being written
    /// (<c>TestSdkSettings__WriteResponse=true</c>, Debug build); otherwise the test runs once.
    /// </summary>
    public sealed class SnapshotRetryTests
    {
        private static int _attempts;

        [Test]
        [SnapshotRetry(3)]
        public void Should_Pass_On_The_Third_Attempt_While_Writing_Snapshots()
        {
            var attempt = Interlocked.Increment(ref _attempts);
            var writing = string.Equals(Environment.GetEnvironmentVariable("TestSdkSettings__WriteResponse"), "true", StringComparison.OrdinalIgnoreCase);

            if (writing && attempt < 3)
            {
                throw new AssertionException($"attempt {attempt} fails on purpose.");
            }

            Assert.Expect.AreEqual(writing ? 3 : 1, attempt,
                                   because: "the test is repeated only while snapshots are written, otherwise it runs exactly once.",
                                   fix: "Check SnapshotRetryAttribute.ShouldRetry.");
        }
    }
}