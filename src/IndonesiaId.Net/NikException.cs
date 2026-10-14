namespace IndonesiaId;

/// <summary>Thrown by <see cref="NikNumber.Parse(string?)"/> when the NIK is invalid.</summary>
public sealed class NikException : FormatException
{
    /// <summary>Initializes a new instance for the given validation failure.</summary>
    /// <param name="error">The reason validation failed.</param>
    public NikException(NikError error)
        : base($"Invalid NIK: {error}.")
    {
        Error = error;
    }

    /// <summary>Gets the reason validation failed.</summary>
    public NikError Error { get; }
}
