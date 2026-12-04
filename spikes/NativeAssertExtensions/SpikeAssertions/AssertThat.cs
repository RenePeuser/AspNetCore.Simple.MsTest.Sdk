using System.Runtime.CompilerServices;
using System.Text;

namespace SpikeAssertions;

/// <summary>
/// Stands in for the future core implementation of all custom asserts:
/// the logic and the AI/human-optimized output exist exactly once.
/// </summary>
public sealed class AssertThat
{
    public static AssertThat Instance { get; } = new();

    private AssertThat()
    {
    }

    public void IsTrue(bool condition,
                       string because,
                       string fix,
                       [CallerArgumentExpression(nameof(condition))] string expression = "")
    {
        if (condition)
        {
            return;
        }

        throw Failure.Create(Message(expression, because, fix));
    }

    /// <summary>The expected output, shared by every framework's must-fail test.</summary>
    public static string Message(string expression, string because, string fix)
    {
        return new StringBuilder()
               .Append("ASSERTION FAILED: IsTrue").Append('\n')
               .Append("Problem    : expected true, but was false").Append('\n')
               .Append("Expression : ").Append(expression).Append('\n')
               .Append("Because    : ").Append(because).Append('\n')
               .Append("Fix        : ").Append(fix)
               .ToString();
    }
}
