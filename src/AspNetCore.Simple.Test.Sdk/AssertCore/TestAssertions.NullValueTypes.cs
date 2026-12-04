using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace AspNetCore.Simple.Test.Sdk
{
    internal sealed partial class TestAssertions
    {
        /// <summary>Neutral logic of <c>IsNull</c> for nullable value types.</summary>
        internal void IsNull<T>(T? value,
                                string because,
                                string fix,
                                string valueName,
                                string callerFilePath,
                                string callerMemberName,
                                int callerLineNumber,
                                Assembly callingAssembly) where T : struct
        {
            if (!value.HasValue)
            {
                return;
            }

            var output = BuildNullAssertionOutput(expectNull: true,
                                                  valueName: valueName,
                                                  actualValue: value.Value,
                                                  actualType: typeof(T),
                                                  because: because,
                                                  fix: fix,
                                                  callerFilePath: callerFilePath,
                                                  callerMemberName: callerMemberName,
                                                  callerLineNumber: callerLineNumber,
                                                  callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }

        /// <summary>Neutral logic of <c>IsNotNull</c> for nullable value types.</summary>
        internal void IsNotNull<T>([NotNull] T? value,
                                   string because,
                                   string fix,
                                   string valueName,
                                   string callerFilePath,
                                   string callerMemberName,
                                   int callerLineNumber,
                                   Assembly callingAssembly) where T : struct
        {
            if (value.HasValue)
            {
                return;
            }

            var output = BuildNullAssertionOutput<T?>(expectNull: false,
                                                      valueName: valueName,
                                                      actualValue: null,
                                                      actualType: typeof(T),
                                                      because: because,
                                                      fix: fix,
                                                      callerFilePath: callerFilePath,
                                                      callerMemberName: callerMemberName,
                                                      callerLineNumber: callerLineNumber,
                                                      callingAssembly: callingAssembly);

            throw Failure.Create(output);
        }
    }
}
