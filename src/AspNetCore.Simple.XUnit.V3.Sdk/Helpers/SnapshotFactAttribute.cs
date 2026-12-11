using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace AspNetCore.Simple.XUnit.V3.Sdk
{
    /// <summary>
    /// A <c>[Fact]</c> that is repeated while snapshots are being written (eventual consistency, flaky integration points).
    /// Only the last attempt is reported to the runner; outside of snapshot writing the test runs exactly once.
    /// </summary>
    [XunitTestCaseDiscoverer(typeof(SnapshotFactDiscoverer))]
    public sealed class SnapshotFactAttribute(int maxRetries,
                                              [CallerFilePath] string? sourceFilePath = null,
                                              [CallerLineNumber] int sourceLineNumber = -1) : FactAttribute(sourceFilePath, sourceLineNumber)
    {
        /// <summary>The maximum number of attempts while snapshots are being written.</summary>
        public int MaxRetries { get; } = maxRetries;
    }

    /// <summary>Creates the retrying test case for <see cref="SnapshotFactAttribute"/>.</summary>
    public sealed class SnapshotFactDiscoverer : FactDiscoverer
    {
        /// <inheritdoc />
        protected override IXunitTestCase CreateTestCase(ITestFrameworkDiscoveryOptions discoveryOptions,
                                                         IXunitTestMethod testMethod,
                                                         IFactAttribute factAttribute)
        {
            var details = TestIntrospectionHelper.GetTestCaseDetails(discoveryOptions, testMethod, factAttribute);

            return new SnapshotXunitTestCase(((SnapshotFactAttribute)factAttribute).MaxRetries,
                                             details.ResolvedTestMethod,
                                             details.TestCaseDisplayName,
                                             details.UniqueID,
                                             details.Explicit,
                                             factAttribute.SkipExceptions,
                                             details.SkipReason,
                                             details.SkipType,
                                             details.SkipUnless,
                                             details.SkipWhen,
                                             TestIntrospectionHelper.GetTraits(testMethod, null),
                                             timeout: details.Timeout);
        }
    }

    /// <summary>A test case that runs its test again until it passes, as long as snapshots are being written.</summary>
    public sealed class SnapshotXunitTestCase : XunitTestCase, ISelfExecutingXunitTestCase
    {
        private int _maxRetries;

        /// <summary>Called by the de-serializer.</summary>
        [Obsolete("Called by the de-serializer; should only be called by deriving classes for de-serialization purposes")]
        public SnapshotXunitTestCase()
        {
        }

        internal SnapshotXunitTestCase(int maxRetries,
                                       IXunitTestMethod testMethod,
                                       string testCaseDisplayName,
                                       string uniqueID,
                                       bool @explicit,
                                       Type[]? skipExceptions,
                                       string? skipReason,
                                       Type? skipType,
                                       string? skipUnless,
                                       string? skipWhen,
                                       Dictionary<string, HashSet<string>>? traits,
                                       int? timeout)
            : base(testMethod, testCaseDisplayName, uniqueID, @explicit, skipExceptions, skipReason, skipType, skipUnless, skipWhen, traits, timeout: timeout)
        {
            _maxRetries = maxRetries;
        }

        /// <inheritdoc />
        protected override void Serialize(IXunitSerializationInfo info)
        {
            base.Serialize(info);
            info.AddValue(nameof(_maxRetries), _maxRetries);
        }

        /// <inheritdoc />
        protected override void Deserialize(IXunitSerializationInfo info)
        {
            base.Deserialize(info);
            _maxRetries = info.GetValue<int>(nameof(_maxRetries));
        }

        /// <inheritdoc />
        public async ValueTask<RunSummary> Run(ExplicitOption explicitOption,
                                               IMessageBus messageBus,
                                               object?[] constructorArguments,
                                               ExceptionAggregator aggregator,
                                               CancellationTokenSource cancellationTokenSource,
                                               ParallelMode parallelMode,
                                               ExecutionScheduler scheduler,
                                               FixtureMappingManager methodFixtureMappings)
        {
            var callingAssembly = TestMethod.Method.DeclaringType!.Assembly;
            var writeResponseService = HttpClientAssertExtensions.GetService<IWriteResponseService>(callingAssembly);
            var attempts = writeResponseService.ShouldWriteResponse(false, callingAssembly) ? _maxRetries : 1;

            RunSummary summary = default;

            for (var attempt = 1; attempt <= attempts; attempt++)
            {
                var last = attempt == attempts;
                using var bufferedBus = new BufferedMessageBus(messageBus);
                var attemptAggregator = aggregator.Clone();

                summary = await XunitTestCaseRunner.Instance.Run(this,
                                                                 await CreateTests().ConfigureAwait(false),
                                                                 last ? messageBus : bufferedBus,
                                                                 attemptAggregator,
                                                                 cancellationTokenSource,
                                                                 parallelMode,
                                                                 scheduler,
                                                                 TestCaseDisplayName,
                                                                 SkipReason,
                                                                 explicitOption,
                                                                 constructorArguments,
                                                                 methodFixtureMappings).ConfigureAwait(false);

                if (summary.Failed == 0 || last)
                {
                    bufferedBus.Flush();
                    return summary;
                }
            }

            return summary;
        }

        private sealed class BufferedMessageBus(IMessageBus inner) : IMessageBus
        {
            private readonly List<IMessageSinkMessage> _messages = [];

            public bool QueueMessage(IMessageSinkMessage message)
            {
                _messages.Add(message);
                return true;
            }

            public void Flush()
            {
                foreach (var message in _messages)
                {
                    inner.QueueMessage(message);
                }

                _messages.Clear();
            }

            public void Dispose()
            {
            }
        }
    }
}