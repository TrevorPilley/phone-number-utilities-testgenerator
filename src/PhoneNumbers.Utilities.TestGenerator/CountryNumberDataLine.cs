// Represents a line in a data file
internal sealed record CountryNumberDataLine(
    string? GeographicArea,
    char[] Hints,
    char Kind,
    string? NationalDestinationCode,
    string SubscriberNumber
);
