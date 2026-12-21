internal static class DataFileReader
{
    internal static List<CountryNumberDataLine> ReadData(string dataFilePath)
    {
        var data = new List<CountryNumberDataLine>();

        using var dataFile = File.OpenRead(dataFilePath);
        using var dataFileReader = new StreamReader(dataFile);

        string? line;

        while ((line = dataFileReader.ReadLine()) != null)
        {
            if (string.IsNullOrEmpty(line) || line[0] == '#')
            {
                continue;
            }

            // Kind | NdcRanges | GeoArea | SnRanges | Hints
            //  0   |     1     |    2    |    3     |  4
            var lineParts = line.Split('|');
            var ndcRanges = lineParts[1].Split(',');
            var hints = NormalizeHints(lineParts[4]);

            // further improve this so we only get the overall lower and upper
            // when the ndc is also a range
            foreach (var ndcRange in ndcRanges)
            {
                foreach (var ndc in ndcRange.Split('-'))
                {
                    var snRanges = lineParts[3].Split(',');

                    foreach (var snPart in snRanges)
                    {
                        foreach (var sn in snPart.Split('-'))
                        {
                            data.Add(new CountryNumberDataLine(
                                GeographicArea: lineParts[2],
                                Hints: hints,
                                Kind: lineParts[0][0],
                                NationalDestinationCode: ndc,
                                SubscriberNumber: sn
                            ));
                        }
                    }
                }
            }
        }

        return data;
    }

    private static char[] NormalizeHints(string hints)
    {
        if (hints.Length == 0)
        {
            return [];
        }

        var hintValues = hints.Split(',');

        if (hintValues.Any(string.IsNullOrWhiteSpace))
        {
            throw new FormatException($"Hints '{hints}' contain an empty value.");
        }

        var normalizedHints = hintValues.Select(x => x.Trim()).Distinct().Order().ToArray();
        if (normalizedHints.Any(x => x.Length != 1))
        {
            throw new FormatException($"Hints '{hints}' contain a value that is not a single character.");
        }

        return [.. normalizedHints.Select(x => x[0])];
    }
}
