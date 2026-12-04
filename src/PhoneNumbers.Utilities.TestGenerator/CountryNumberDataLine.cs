// Represents a line in a data file
internal sealed record CountryNumberDataLine(
    string? GeographicArea,
    char Hint,
    char Kind,
    string? NationalDestinationCode,
    string SubscriberNumber
);
