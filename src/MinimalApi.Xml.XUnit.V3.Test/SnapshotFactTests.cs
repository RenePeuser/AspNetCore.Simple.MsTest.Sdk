using System;
using System.Threading;
using Xunit;
using Xunit.Sdk;

namespace MinimalApi.Xml.XUnit.V3.Test
{
    /// <summary>
    /// <see cref="SnapshotFactAttribute"/> retries only while snapshots are being written
    /// (<c>TestSdkSettings__WriteResponse=true</c>, Debug build); otherwise the test runs once.
    /// </summary>
    public sealed class SnapshotFactTests
    {
        private static int _attempts;

        [SnapshotFact(maxRetries: 3)]
        public void Should_Pass_On_The_Third_Attempt_While_Writing_Snapshots()
        {
            var attempt = Interlocked.Increment(ref _attempts);
            var writing = string.Equals(Environment.GetEnvironmentVariable("TestSdkSettings__WriteResponse"), "true", StringComparison.OrdinalIgnoreCase);

            if (writing && attempt < 3)
            {
                throw new XunitException($"attempt {attempt} fails on purpose.");
            }

            Assert.Equal(writing ? 3 : 1, attempt);
        }
    }
}