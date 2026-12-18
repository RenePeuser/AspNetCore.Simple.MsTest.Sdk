using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using Argument.Check;

namespace AspNetCore.Simple.Test.Sdk
{
    /// <summary>
    /// The one place that decides which exception reports a failed assertion.
    /// Every assert of the sdk creates its exception here and every place that must let an assertion
    /// failure pass untouched asks here, so the test framework behind the sdk is exchanged without
    /// touching a single assert. The framework is found through its <see cref="ITestFrameworkAdapter"/>.
    /// </summary>
    internal static class Failure
    {
        // Marks exceptions created by a replaced factory. The adapter recognises its own exception type.
        private const string MarkerKey = "AspNetCore.Simple.Test.Sdk.Failure";

        private const string AdapterAssemblyPrefix = "AspNetCore.Simple.";

        // The framework packages in the order they are tried when none is loaded yet.
        private static readonly string[] KnownAdapterAssemblies =
        [
            "AspNetCore.Simple.MsTest.Sdk",
            "AspNetCore.Simple.XUnit.V3.Sdk",
            "AspNetCore.Simple.TUnit.Sdk",
            "AspNetCore.Simple.NUnit.Sdk",
        ];

        // Scoped per async flow: tests run in parallel, a replaced factory must never leak into a neighbour.
        private static readonly AsyncLocal<Func<string, Exception>?> ScopedFactory = new();

        private static readonly Lazy<ITestFrameworkAdapter> Adapter = new(() => ResolveAdapter(AppDomain.CurrentDomain.GetAssemblies(),
                                                                                                 LoadAssembly));

        /// <summary>
        /// Creates the exception that reports a failed assertion with the given, already rendered message.
        /// </summary>
        /// <param name="message">The rendered failure message.</param>
        /// <returns>The exception to throw.</returns>
        internal static Exception Create(string message)
        {
            var factory = ScopedFactory.Value;

            // The one gate: whatever wrote the message, it leaves in the configured OutputMode.
            message = FailureOutputConverter.Apply(message);

            var exception = factory is null
                                ? Adapter.Value.CreateFailure(message)
                                : factory(message);

            exception.Data[MarkerKey] = true;

            return exception;
        }

        /// <summary>
        /// Fails with the given, already rendered message. Does not return.
        /// </summary>
        /// <param name="message">The rendered failure message.</param>
        internal static void Fail(string message)
        {
            throw Create(message);
        }

        /// <summary>
        /// Tells whether the exception reports a failed assertion and must pass through untouched,
        /// instead of being wrapped as an unexpected error.
        /// </summary>
        /// <param name="exception">The exception to inspect.</param>
        /// <returns><c>true</c> when the exception is an assertion failure.</returns>
        internal static bool IsFailure(Exception exception)
        {
            Throw.IfNull(exception);

            return exception.Data.Contains(MarkerKey) || exception is TestFailureException || Adapter.Value.IsFailure(exception);
        }

        /// <summary>
        /// Replaces the exception factory for the current async flow until the returned scope is disposed.
        /// </summary>
        /// <param name="factory">Creates the exception for a rendered failure message.</param>
        /// <returns>The scope that restores the previous factory when disposed.</returns>
        internal static IDisposable UseFactory(Func<string, Exception> factory)
        {
            Throw.IfNull(factory);

            var previous = ScopedFactory.Value;

            ScopedFactory.Value = factory;

            return new Scope(previous);
        }

        /// <summary>
        /// Finds the adapter of the test framework: first among the assemblies that are already loaded, then by loading the
        /// known framework packages by name. A test that only used types of the core may never have loaded its package.
        /// </summary>
        /// <param name="loadedAssemblies">The assemblies that are loaded right now.</param>
        /// <param name="load">Loads an assembly by name, or returns <c>null</c> when it is not there.</param>
        /// <returns>The adapter, or a neutral one that throws <see cref="TestFailureException"/>.</returns>
        internal static ITestFrameworkAdapter ResolveAdapter(IEnumerable<Assembly> loadedAssemblies,
                                                             Func<string, Assembly?> load)
        {
            Throw.IfNull(loadedAssemblies);
            Throw.IfNull(load);

            var coreAssembly = typeof(Failure).Assembly;

            foreach (var assembly in loadedAssemblies)
            {
                var name = assembly.GetName().Name;

                if (assembly == coreAssembly || name is null || !name.StartsWith(AdapterAssemblyPrefix, StringComparison.Ordinal))
                {
                    continue;
                }

                var adapter = CreateAdapter(assembly);

                if (adapter is not null)
                {
                    return adapter;
                }
            }

            foreach (var name in KnownAdapterAssemblies)
            {
                var assembly = load(name);

                var adapter = assembly is null
                                  ? null
                                  : CreateAdapter(assembly);

                if (adapter is not null)
                {
                    return adapter;
                }
            }

            return new NeutralAdapter();
        }

        private static ITestFrameworkAdapter? CreateAdapter(Assembly assembly)
        {
            var attribute = assembly.GetCustomAttribute<TestFrameworkAdapterAttribute>();

            return attribute is null
                       ? null
                       : Activator.CreateInstance(attribute.AdapterType, nonPublic: true) as ITestFrameworkAdapter;
        }

        private static Assembly? LoadAssembly(string name)
        {
            try
            {
                return Assembly.Load(new AssemblyName(name));
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (FileLoadException)
            {
                return null;
            }
        }

        private sealed class NeutralAdapter : ITestFrameworkAdapter
        {
            public Exception CreateFailure(string message)
            {
                return new TestFailureException(message);
            }

            public bool IsFailure(Exception exception)
            {
                return exception is TestFailureException;
            }
        }

        private sealed class Scope(Func<string, Exception>? previous) : IDisposable
        {
            public void Dispose()
            {
                ScopedFactory.Value = previous;
            }
        }
    }
}
