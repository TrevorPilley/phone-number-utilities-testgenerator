// Represents a line in a data file
internal sealed record CountryNumberDataLine(
    string? GeographicArea,
    string Hints,
    char Kind,
    string? NationalDestinationCode,
    string SubscriberNumber
);
