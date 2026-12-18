using System.Linq;

namespace MinimalApi.Xml.TUnit.Test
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
        [Test]
        [EnumTestCase<Fruit>("sweet")]
        public void Every_Enum_Value_Should_Become_A_Row(Fruit fruit,
                                                         string taste)
        {
            Assert.Expect.AreEqual("sweet", taste,
                                 because: "the extra parameter has to follow the enum value in every row.",
                                 fix: "Check RequestCaseData.Enum: it yields the value first, then the extra parameters.");
            Assert.Expect.IsTrue(System.Enum.IsDefined(fruit),
                               because: "every row carries a defined enum value.",
                               fix: "Check RequestCaseData.Enum.");
        }

        [Test]
        public void Enum_Rows_Should_Cover_All_Values()
        {
            var method = typeof(EnumTestCaseTests).GetMethod(nameof(Every_Enum_Value_Should_Become_A_Row))!;
            var rows = new EnumTestCaseAttribute<Fruit>("sweet").GetRows(method);

            Assert.Expect.AreEqual(3, rows.Count,
                                 because: "Fruit has three values, so the theory runs three times.",
                                 fix: "Check RequestCaseData.Enum.");
            Assert.Expect.AreEqual("Apple, Pear, Plum", string.Join(", ", rows.Select(row => row[0])),
                                 because: "the rows follow the declaration order of the enum.",
                                 fix: "Check RequestCaseData.Enum.");
        }
    }
}