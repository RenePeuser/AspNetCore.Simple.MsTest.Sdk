using System;
using System.Threading.Tasks;

namespace AspNetCore.Simple.TUnit.Sdk
{
    /// <summary>
    /// Repeats a <c>[Test]</c> while snapshots are being written (eventual consistency, flaky integration points).
    /// Outside of snapshot writing the test runs exactly once and its failure is final. Only the last attempt is reported.
    /// </summary>
    public sealed class SnapshotRetryAttribute(int maxRetries) : RetryAttribute(Math.Max(maxRetries - 1, 0))
    {
        /// <summary>The maximum number of attempts while snapshots are being written.</summary>
        public int MaxRetries { get; } = maxRetries;

        /// <inheritdoc />
        public override Task<bool> ShouldRetry(TestContext context,
                                               Exception exception,
                                               int currentRetryCount)
        {
            var callingAssembly = context.Metadata.TestDetails.ClassType.Assembly;
            var writeResponseService = HttpClientAssertExtensions.GetService<IWriteResponseService>(callingAssembly);

            return Task.FromResult(writeResponseService.ShouldWriteResponse(false, callingAssembly));
        }
    }
}