using System;
using System.Linq;
using System.Reflection;
using AspNetCore.Simple.MsTest.Sdk;

namespace Core.Test.Core
{
    /// <summary>
    ///     Pins the public namespace surface of the two assemblies the package ships. Every public type of an
    ///     assembly lives in the ONE root namespace of that assembly, so the folder structure stays an
    ///     implementation detail: moving a file to another folder must never remove a namespace a consumer has a
    ///     <c>using</c> for - that would turn a pure refactoring into a breaking change and every consumer build red.
    ///     The core (framework-neutral) owns <c>AspNetCore.Simple.Test.Sdk</c>; the MSTest assembly keeps
    ///     <c>AspNetCore.Simple.MsTest.Sdk</c>, the namespace existing users already import.
    /// </summary>
    [TestClass]
    [TestCategory("MsTest Contract")]
    public sealed class PublicNamespaceContractTests
    {
        private const string CoreNamespace = "AspNetCore.Simple.Test.Sdk";

        private const string MsTestNamespace = "AspNetCore.Simple.MsTest.Sdk";

        private static readonly Assembly CoreAssembly = typeof(HttpClientAssertExtensions).Assembly;

        private static readonly Assembly MsTestAssembly = typeof(AssertThat).Assembly;

        [TestMethod]
        public void Core_Public_Types_Should_Live_In_The_Core_Namespace()
        {
            AssertRootNamespace(CoreAssembly, CoreNamespace, "AspNetCore.Simple.Test.Sdk.csproj.DotSettings");
        }

        [TestMethod]
        public void MsTest_Public_Types_Should_Live_In_The_MsTest_Namespace()
        {
            AssertRootNamespace(MsTestAssembly, MsTestNamespace, "AspNetCore.Simple.MsTest.Sdk.csproj.DotSettings");
        }

        [TestMethod]
        public void The_Assemblies_Should_Stay_Separate()
        {
            // The core must never end up in the MSTest assembly (or the other way round): the neutral code
            // is what the xUnit and NUnit packages reuse, and it must not know MSTest.
            Assert.That.AreNotEqual(CoreAssembly,
                                    MsTestAssembly,
                                    because: "The http entry points (HttpClientAssertExtensions) belong to the framework-neutral core, the Assert.That entry points (AssertThat) to the MSTest assembly.",
                                    fix: "Move the type back to the assembly it belongs to.");

            var coreReferencesMsTest = CoreAssembly.GetReferencedAssemblies()
                                                   .Any(reference => reference.Name!.StartsWith("Microsoft.VisualStudio.TestPlatform.TestFramework", StringComparison.Ordinal)
                                                                     || reference.Name.StartsWith("MSTest", StringComparison.Ordinal));

            Assert.That.IsFalse(coreReferencesMsTest,
                                because: "The core is shared by every test framework package; a reference to MSTest would pull MSTest into the xUnit and NUnit users.",
                                fix: "Remove the MSTest usage from the core and route it through the failure seam / the framework adapter.");
        }

        [TestMethod]
        public void FluentBuilder_Attribute_Should_Keep_The_Name_The_Analyzers_Match()
        {
            // MSTESTSDK001/002 find the fluent builders by this exact name (FluentBuilderMarker), not by a
            // symbol reference. If the attribute moves, the analyzers silently stop reporting forgotten
            // terminals - and a dangling chain is a test that never sends its request and stays green.
            const string analyzerMarkerName = "AspNetCore.Simple.Test.Sdk.FluentBuilderAttribute";

            var attributeType = CoreAssembly.GetType(analyzerMarkerName);

            Assert.That.IsNotNull(attributeType,
                                  because: $"The analyzers match '{analyzerMarkerName}' by name; without a type of that name they detect nothing.",
                                  fix: "Move FluentBuilderAttribute back, or change FluentBuilderMarker.FluentBuilderAttributeName (analyzer) and FluentApiStub (analyzer tests) in the same commit.");
        }

        private static void AssertRootNamespace(Assembly assembly,
                                                string rootNamespace,
                                                string dotSettingsFile)
        {
            var leaked = assembly.GetExportedTypes()
                                 .Where(type => type.Namespace != rootNamespace)
                                 .Select(type => type.FullName)
                                 .Order(StringComparer.Ordinal)
                                 .ToList();

            Assert.That.IsEmpty(leaked,
                                because: $"Every public type of '{assembly.GetName().Name}' belongs to '{rootNamespace}'. A sub-namespace mirrors the folder structure, and the next restructuring would delete a namespace consumers import. Leaked: {string.Join(", ", leaked)}",
                                fix: $"Change the type's namespace to '{rootNamespace}' and add its folder to NamespaceFoldersToSkip in {dotSettingsFile}.");
        }
    }
}
