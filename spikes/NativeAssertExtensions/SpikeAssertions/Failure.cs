using System;
namespace SpikeAssertions;

/// <summary>Neutral fallback exception, used when no framework package registered its own type.</summary>
public sealed class SpikeAssertionException : Exception
{
    public SpikeAssertionException()
    {
    }

    public SpikeAssertionException(string message) : base(message)
    {
    }

    public SpikeAssertionException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

/// <summary>
/// The single seam between the neutral core and a test framework:
/// each framework package only tells the core which exception type to throw.
/// </summary>
public static class Failure
{
    public static Func<string, Exception> Factory { get; set; } = message => new SpikeAssertionException(message);

    public static Exception Create(string message) => Factory(message);
}
