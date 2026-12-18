using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace MinimalApi.Xml.XUnit.V3.Test
{
    public enum Fruit
    {
        Apple,
        Pear,
        Plum
    }

    /// <summary>
    /// <c>[EnumTestCase]</c> on xUnit: one theory row per enum value, extra parameters follow the value.
    /// </summary>
    public sealed class EnumTestCaseTests
    {
        [Theory]
        [EnumTestCase<Fruit>("sweet")]
        public void Every_Enum_Value_Should_Become_A_Row(Fruit fruit,
                                                         string taste)
        {
            Assert.That.AreEqual("sweet", taste,
                                 because: "the extra parameter has to follow the enum value in every row.",
                                 fix: "Check RequestCaseData.Enum: it yields the value first, then the extra parameters.");
            Assert.That.IsTrue(System.Enum.IsDefined(fruit),
                               because: "every row carries a defined enum value.",
                               fix: "Check RequestCaseData.Enum.");
        }

        [Fact]
        public async Task Enum_Rows_Should_Cover_All_Values()
        {
            var method = typeof(EnumTestCaseTests).GetMethod(nameof(Every_Enum_Value_Should_Become_A_Row))!;

            await using var tracker = new Xunit.Sdk.DisposalTracker();
            var rows = await new EnumTestCaseAttribute<Fruit>("sweet").GetData(method, tracker);

            Assert.That.AreEqual(3, rows.Count,
                                 because: "Fruit has three values, so the theory runs three times.",
                                 fix: "Check RequestCaseData.Enum.");
            Assert.That.AreEqual("Apple, Pear, Plum", string.Join(", ", rows.Select(row => row.GetData()[0])),
                                 because: "the rows follow the declaration order of the enum.",
                                 fix: "Check RequestCaseData.Enum.");
        }
    }
}