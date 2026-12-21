using System.Text;
using Humanizer;

internal static class TestFileWriter
{
    private static readonly char s_lF = '\n';

    private static string LookUpTrunkPrefix(string countryCode) =>
        countryCode switch
        {
            "AE" or "AL" or "AT" or "AU" or "AX" or "BA" or "BE" or "BG" or "BR" or "CH" or "DE" or "EG" or "FI" or "FR" or "GB" or "GG" or "GF" or "GP" or "HR" or "IE" or "IM" or "IL" or "JE" or "JP" or "JO" or "KE" or "MD" or "ME" or "MK" or "MQ" or "NL" or "NG" or "NZ" or "PE" or "RE" or "RO" or "RS" or "SA" or "SE" or "SK" or "SI" or "TH" or "TR" or "TW" or "TZ" or "UA" or "UG" or "XK" or "YE" or "YT" or "ZA" => "0",
            "HU" => "06",
            "BY" or "KZ" or "LT" or "RU" => "8",
            _ => string.Empty,
        };

    private static string CountryCodeToCountryInfoName(string countryCode) =>
        countryCode switch
        {
            "AD" => "Andorra",
            "AE" => "UnitedArabEmirates",
            "AG" => "AntiguaAndBarbuda",
            "AI" => "Anguilla",
            "AL" => "Albania",
            "AS" => "AmericanSamoa",
            "AT" => "Austria",
            "AU" => "Australia",
            "AX" => "AlandIslands",
            "BA" => "BosniaAndHerzegovina",
            "BB" => "Barbados",
            "BE" => "Belgium",
            "BG" => "Bulgaria",
            "BM" => "Bermuda",
            "BR" => "Brazil",
            "BS" => "Bahamas",
            "BY" => "Belarus",
            "CA" => "Canada",
            "CH" => "Switzerland",
            "CO" => "Colombia",
            "CZ" => "Czechia",
            "CY" => "Cyprus",
            "DE" => "Germany",
            "DK" => "Denmark",
            "DM" => "Dominica",
            "DO" => "DominicanRepublic",
            "EE" => "Estonia",
            "EG" => "Egypt",
            "ES" => "Spain",
            "FI" => "Finland",
            "FK" => "FalklandIslands",
            "FO" => "FaroeIslands",
            "FR" => "France",
            "GD" => "Grenada",
            "GB" => "UnitedKingdom",
            "GG" => "Guernsey",
            "GF" => "FrenchGuiana",
            "GI" => "Gibraltar",
            "GL" => "Greenland",
            "GP" => "Guadeloupe",
            "GR" => "Greece",
            "GU" => "Guam",
            "HK" => "HongKong",
            "HR" => "Croatia",
            "HU" => "Hungary",
            "IE" => "Ireland",
            "IL" => "Israel",
            "IM" => "IsleOfMan",
            "IS" => "Iceland",
            "IT" => "Italy",
            "JP" => "Japan",
            "JO" => "Jordan",
            "JE" => "Jersey",
            "JM" => "Jamaica",
            "KE" => "Kenya",
            "KN" => "SaintKittsAndNevis",
            "KY" => "CaymanIslands",
            "KZ" => "Kazakhstan",
            "LC" => "SaintLucia",
            "LT" => "Lithuania",
            "LI" => "Liechtenstein",
            "LU" => "Luxembourg",
            "LV" => "Latvia",
            "MC" => "Monaco",
            "MD" => "Moldova",
            "ME" => "Montenegro",
            "MK" => "NorthMacedonia",
            "MO" => "Macao",
            "MP" => "NorthernMarianaIslands",
            "MQ" => "Martinique",
            "MS" => "Montserrat",
            "MT" => "Malta",
            "MX" => "Mexico",
            "NL" => "Netherlands",
            "NG" => "Nigeria",
            "NO" => "Norway",
            "NZ" => "NewZealand",
            "OM" => "Oman",
            "PE" => "Peru",
            "PG" => "PapuaNewGuinea",
            "PL" => "Poland",
            "PR" => "PuertoRico",
            "PT" => "Portugal",
            "QA" => "Qatar",
            "RE" => "Reunion",
            "RO" => "Romania",
            "RS" => "Serbia",
            "RU" => "Russia",
            "SA" => "SaudiArabia",
            "SE" => "Sweden",
            "SG" => "Singapore",
            "SK" => "Slovakia",
            "SI" => "Slovenia",
            "SM" => "SanMarino",
            "SX" => "SintMaarten",
            "TC" => "TurksAndCaicosIslands",
            "TH" => "Thailand",
            "TR" => "Turkiye",
            "TT" => "TrinidadAndTobago",
            "TW" => "Taiwan",
            "TZ" => "Tanzania",
            "UA" => "Ukraine",
            "UG" => "Uganda",
            "US" => "UnitedStates",
            "VC" => "SaintVincentAndTheGrenadines",
            "VI" => "UnitedStatesVirginIslands",
            "VG" => "BritishVirginIslands",
            "XK" => "Kosovo",
            "YE" => "Yemen",
            "YT" => "Mayotte",
            "ZA" => "SouthAfrica",
            _ => throw new NotSupportedException(countryCode),
        };

    internal static void WriteTests(
        string countryCode,
        string testOutputPath,
        bool customParser,
        List<CountryNumberDataLine> dataLines)
    {
        var geoFileName = customParser
            ? $"{countryCode}PhoneNumberParserTests_GeographicPhoneNumber.cs"
            : $"DefaultPhoneNumberParserTests_{countryCode}_GeographicNumber.cs";

        var geoOutputFile = Path.Combine(testOutputPath, geoFileName);

        DeleteFileIfExists(geoOutputFile);

        if (dataLines.Any(x => x.Kind == 'G'))
        {
            using var geoWriter = WriteFileStart(countryCode, geoOutputFile, customParser);
            WriteGeoTests(countryCode, geoWriter, dataLines.Where(x => x.Kind == 'G'));
            WriteFileEnd(geoWriter);
        }

        var mobileFileName = customParser
            ? $"{countryCode}PhoneNumberParserTests_MobilePhoneNumber.cs"
            : $"DefaultPhoneNumberParserTests_{countryCode}_MobilePhoneNumber.cs";

        var mobileOutputFile = Path.Combine(testOutputPath, mobileFileName);

        DeleteFileIfExists(mobileOutputFile);

        if (dataLines.Any(x => x.Kind == 'M'))
        {
            using var mobileWriter = WriteFileStart(countryCode, mobileOutputFile, customParser);
            WriteMobileTests(countryCode, mobileWriter, dataLines.Where(x => x.Kind == 'M'));
            WriteFileEnd(mobileWriter);
        }

        var nonGeoFileName = customParser
            ? $"{countryCode}PhoneNumberParserTests_NonGeographicPhoneNumber.cs"
            : $"DefaultPhoneNumberParserTests_{countryCode}_NonGeographicPhoneNumber.cs";

        var nonGeoOutputFile = Path.Combine(testOutputPath, nonGeoFileName);

        DeleteFileIfExists(nonGeoOutputFile);

        if (dataLines.Any(x => x.Kind == 'N'))
        {
            using var nonGeoWriter = WriteFileStart(countryCode, nonGeoOutputFile, customParser);
            WriteNonGeoTests(countryCode, nonGeoWriter, dataLines.Where(x => x.Kind == 'N'));
            WriteFileEnd(nonGeoWriter);
        }
    }

    private static void DeleteFileIfExists(string testFilePath)
    {
        if (File.Exists(testFilePath))
        {
            File.Delete(testFilePath);
        }
    }

    private static void WriteFileEnd(StreamWriter writer)
    {
        writer.Write("}" + s_lF);
        writer.Flush();
        writer.Dispose();
    }

    private static StreamWriter WriteFileStart(string countryCode, string testFilePath, bool customParser)
    {
        Console.WriteLine("\tCreating {0}", Path.GetFileName(testFilePath));

        var fileStream = File.Create(testFilePath);
        var writer = new StreamWriter(fileStream, new UTF8Encoding(false));

        writer.Write("namespace PhoneNumbers.Tests.Parsers;" + s_lF);
        writer.Write(s_lF);

        writer.Write("/// <summary>" + s_lF);
        writer.Write($"/// Contains unit tests for the <see cref=\"{(customParser ? countryCode : "Default")}PhoneNumberParser\"/> class for {CountryCodeToCountryInfoName(countryCode).Humanize(LetterCasing.Title)} <see cref=\"PhoneNumber\"/>s." + s_lF);
        writer.Write("/// </summary>" + s_lF);

        writer.Write($"public class {Path.GetFileNameWithoutExtension(testFilePath)}" + s_lF);
        writer.Write("{" + s_lF);

        if (customParser)
        {
            writer.Write($"    private static readonly PhoneNumberParser s_parser = {countryCode}PhoneNumberParser.Create();" + s_lF);
        }
        else
        {
            writer.Write($"    private static readonly PhoneNumberParser s_parser = DefaultPhoneNumberParser.Create(CountryInfo.{CountryCodeToCountryInfoName(countryCode)});" + s_lF);
        }

        return writer;
    }

    private static void WriteGeoTests(string countryCode, StreamWriter writer, IEnumerable<CountryNumberDataLine> dataLines)
    {
        foreach (var parentGroup in dataLines.GroupBy(x => x.NationalDestinationCode?.Length > 0 ? x.NationalDestinationCode[0] : '\0'))
        {
            foreach (var group in parentGroup.GroupBy(x => x.NationalDestinationCode?.Length ?? 0).OrderBy(x => x.Key))
            {
                writer.Write(s_lF);
                writer.Write("    [Theory]" + s_lF);

                if (group.First().NationalDestinationCode?.Length > 0)
                {
                    foreach (var inlineData in group.OrderBy(x => x.NationalDestinationCode).ThenBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
                    {
                        writer.Write($"    [InlineData(\"{LookUpTrunkPrefix(countryCode)}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.NationalDestinationCode}\", \"{inlineData.SubscriberNumber}\", \"{inlineData.GeographicArea}\")]" + s_lF);
                    }

                    writer.Write($"    public void Parse_Known_GeographicPhoneNumber_{group.First().NationalDestinationCode![0]}{new string([.. Enumerable.Repeat('X', group.Key - 1)])}_NationalDestinationCode(string value, string NationalDestinationCode, string subscriberNumber, string geographicArea)" + s_lF);
                }
                else
                {
                    foreach (var inlineData in group.OrderBy(x => x.NationalDestinationCode).ThenBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
                    {
                        writer.Write($"    [InlineData(\"{LookUpTrunkPrefix(countryCode)}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.SubscriberNumber}\", \"{inlineData.GeographicArea}\")]" + s_lF);
                    }

                    writer.Write($"    public void Parse_Known_GeographicPhoneNumber(string value, string subscriberNumber, string geographicArea)" + s_lF);
                }

                writer.Write("    {" + s_lF);
                writer.Write("        var parseResult = s_parser.Parse(value);" + s_lF);
                writer.Write("        parseResult.ThrowIfFailure();" + s_lF);
                writer.Write(s_lF);
                writer.Write("        var phoneNumber = parseResult.PhoneNumber;" + s_lF);
                writer.Write(s_lF);
                writer.Write("        Assert.NotNull(phoneNumber);" + s_lF);
                writer.Write("        Assert.IsType<GeographicPhoneNumber>(phoneNumber);" + s_lF);
                writer.Write(s_lF);
                writer.Write("        var geographicPhoneNumber = (GeographicPhoneNumber)phoneNumber;" + s_lF);

                writer.Write($"        Assert.Equal(CountryInfo.{CountryCodeToCountryInfoName(countryCode)}, geographicPhoneNumber.Country);" + s_lF);
                writer.Write("        Assert.Equal(geographicArea, geographicPhoneNumber.GeographicArea);" + s_lF);

                if (group.First().NationalDestinationCode?.Length > 0)
                {
                    writer.Write("        Assert.Equal(NationalDestinationCode, geographicPhoneNumber.NationalDestinationCode);" + s_lF);
                }
                else
                {
                    writer.Write("        Assert.Null(geographicPhoneNumber.NationalDestinationCode);" + s_lF);
                }

                writer.Write("        Assert.Equal(subscriberNumber, geographicPhoneNumber.SubscriberNumber);" + s_lF);
                writer.Write("    }" + s_lF);
            }
        }
    }

    private static void WriteMobileTests(string countryCode, StreamWriter writer, IEnumerable<CountryNumberDataLine> dataLines)
    {
        if (dataLines.Count(x => x.Hints.Length == 0) > 20)
        {
            foreach (var group in dataLines.Where(x => x.Hints.Length == 0).OrderBy(x => x.NationalDestinationCode).GroupBy(x => x.NationalDestinationCode?.Length > 1 ? x.NationalDestinationCode.Substring(0, 2) : String.Empty))
            {
                writer.Write(s_lF);
                writer.Write("    [Theory]" + s_lF);

                if (group.All(x => x.NationalDestinationCode?.Length > 0))
                {
                    foreach (var inlineData in group.OrderBy(x => x.NationalDestinationCode).ThenBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
                    {
                        writer.Write($"    [InlineData(\"{LookUpTrunkPrefix(countryCode)}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.NationalDestinationCode}\", \"{inlineData.SubscriberNumber}\")]" + s_lF);
                    }

                    writer.Write($"    public void Parse_Known_MobilePhoneNumber_{group.Key}{new string([.. Enumerable.Repeat('X', group.First().NationalDestinationCode?.Length - 2 ?? 0)])}_NationalDestinationCode(string value, string NationalDestinationCode, string subscriberNumber)" + s_lF);
                }
                else
                {
                    foreach (var inlineData in group.OrderBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
                    {
                        writer.Write($"    [InlineData(\"{LookUpTrunkPrefix(countryCode)}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.SubscriberNumber}\")]" + s_lF);
                    }

                    writer.Write($"    public void Parse_Known_MobilePhoneNumber(string value, string subscriberNumber)" + s_lF);
                }

                writer.Write("    {" + s_lF);
                writer.Write("        var parseResult = s_parser.Parse(value);" + s_lF);
                writer.Write("        parseResult.ThrowIfFailure();" + s_lF);
                writer.Write(s_lF);
                writer.Write("        var phoneNumber = parseResult.PhoneNumber;" + s_lF);
                writer.Write(s_lF);
                writer.Write("        Assert.NotNull(phoneNumber);" + s_lF);
                writer.Write("        Assert.IsType<MobilePhoneNumber>(phoneNumber);" + s_lF);
                writer.Write(s_lF);
                writer.Write("        var mobilePhoneNumber = (MobilePhoneNumber)phoneNumber;" + s_lF);

                writer.Write($"        Assert.Equal(CountryInfo.{CountryCodeToCountryInfoName(countryCode)}, mobilePhoneNumber.Country);" + s_lF);
                writer.Write("        Assert.False(mobilePhoneNumber.IsPager);" + s_lF);
                writer.Write("        Assert.False(mobilePhoneNumber.IsVirtual);" + s_lF);

                if (group.All(x => x.NationalDestinationCode?.Length > 0))
                {
                    writer.Write("        Assert.Equal(NationalDestinationCode, mobilePhoneNumber.NationalDestinationCode);" + s_lF);
                }
                else
                {
                    writer.Write("        Assert.Null(mobilePhoneNumber.NationalDestinationCode);" + s_lF);
                }

                writer.Write("        Assert.Equal(subscriberNumber, mobilePhoneNumber.SubscriberNumber);" + s_lF);
                writer.Write("    }" + s_lF);
            }
        }
        else if (dataLines.Any(x => x.Hints.Length == 0))
        {
            writer.Write(s_lF);
            writer.Write("    [Theory]" + s_lF);

            if (dataLines.All(x => x.NationalDestinationCode?.Length > 0))
            {
                foreach (var inlineData in dataLines.Where(x => x.Hints.Length == 0).OrderBy(x => x.NationalDestinationCode).ThenBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
                {
                    writer.Write($"    [InlineData(\"{LookUpTrunkPrefix(countryCode)}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.NationalDestinationCode}\", \"{inlineData.SubscriberNumber}\")]" + s_lF);
                }

                writer.Write($"    public void Parse_Known_MobilePhoneNumber(string value, string NationalDestinationCode, string subscriberNumber)" + s_lF);
            }
            else
            {
                foreach (var inlineData in dataLines.Where(x => x.Hints.Length == 0).OrderBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
                {
                    writer.Write($"    [InlineData(\"{LookUpTrunkPrefix(countryCode)}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.SubscriberNumber}\")]" + s_lF);
                }

                writer.Write($"    public void Parse_Known_MobilePhoneNumber(string value, string subscriberNumber)" + s_lF);
            }

            writer.Write("    {" + s_lF);
            writer.Write("        var parseResult = s_parser.Parse(value);" + s_lF);
            writer.Write("        parseResult.ThrowIfFailure();" + s_lF);
            writer.Write(s_lF);
            writer.Write("        var phoneNumber = parseResult.PhoneNumber;" + s_lF);
            writer.Write(s_lF);
            writer.Write("        Assert.NotNull(phoneNumber);" + s_lF);
            writer.Write("        Assert.IsType<MobilePhoneNumber>(phoneNumber);" + s_lF);
            writer.Write(s_lF);
            writer.Write("        var mobilePhoneNumber = (MobilePhoneNumber)phoneNumber;" + s_lF);

            writer.Write($"        Assert.Equal(CountryInfo.{CountryCodeToCountryInfoName(countryCode)}, mobilePhoneNumber.Country);" + s_lF);
            writer.Write("        Assert.False(mobilePhoneNumber.IsPager);" + s_lF);
            writer.Write("        Assert.False(mobilePhoneNumber.IsVirtual);" + s_lF);

            if (dataLines.All(x => x.NationalDestinationCode?.Length > 0))
            {
                writer.Write("        Assert.Equal(NationalDestinationCode, mobilePhoneNumber.NationalDestinationCode);" + s_lF);
            }
            else
            {
                writer.Write("        Assert.Null(mobilePhoneNumber.NationalDestinationCode);" + s_lF);
            }

            writer.Write("        Assert.Equal(subscriberNumber, mobilePhoneNumber.SubscriberNumber);" + s_lF);
            writer.Write("    }" + s_lF);
        }

        WriteMobileHintTests(countryCode, writer, dataLines);
    }

    private static void WriteMobileHintTests(
        string countryCode,
        StreamWriter writer,
        IEnumerable<CountryNumberDataLine> dataLines)
    {
        foreach (var hintGroup in dataLines
            .Where(x => x.Hints.Length > 0)
            .GroupBy(x => new string(x.Hints))
            .OrderBy(x => x.Key))
        {
            var hints = hintGroup.Key.ToCharArray();
            var methodSuffix = string.Concat(hints.Select(GetMobileHintMethodSuffix));
            WriteMobileHintTest(countryCode, writer, hintGroup.ToList(), hints, methodSuffix);
        }
    }

    private static void WriteMobileHintTest(
        string countryCode,
        StreamWriter writer,
        List<CountryNumberDataLine> hintDataLines,
        char[] hints,
        string methodSuffix)
    {
        var allDataLinesHaveNationalDestinationCode = hintDataLines.All(x => x.NationalDestinationCode?.Length > 0);
        var trunkPrefix = hints.Contains('W') ? string.Empty : LookUpTrunkPrefix(countryCode);

        writer.Write(s_lF);
        writer.Write("    [Theory]" + s_lF);

        if (allDataLinesHaveNationalDestinationCode)
        {
            foreach (var inlineData in hintDataLines.OrderBy(x => x.NationalDestinationCode).ThenBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
            {
                writer.Write($"    [InlineData(\"{trunkPrefix}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.NationalDestinationCode}\", \"{inlineData.SubscriberNumber}\")]" + s_lF);
            }

            writer.Write($"    public void Parse_Known_MobilePhoneNumber_{methodSuffix}(string value, string NationalDestinationCode, string subscriberNumber)" + s_lF);
        }
        else
        {
            foreach (var inlineData in hintDataLines.OrderBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
            {
                writer.Write($"    [InlineData(\"{trunkPrefix}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.SubscriberNumber}\")]" + s_lF);
            }

            writer.Write($"    public void Parse_Known_MobilePhoneNumber_{methodSuffix}(string value, string subscriberNumber)" + s_lF);
        }

        writer.Write("    {" + s_lF);
        writer.Write("        var parseResult = s_parser.Parse(value);" + s_lF);
        writer.Write("        parseResult.ThrowIfFailure();" + s_lF);
        writer.Write(s_lF);
        writer.Write("        var phoneNumber = parseResult.PhoneNumber;" + s_lF);
        writer.Write(s_lF);
        writer.Write("        Assert.NotNull(phoneNumber);" + s_lF);
        writer.Write("        Assert.IsType<MobilePhoneNumber>(phoneNumber);" + s_lF);
        writer.Write(s_lF);
        writer.Write("        var mobilePhoneNumber = (MobilePhoneNumber)phoneNumber;" + s_lF);

        writer.Write($"        Assert.Equal(CountryInfo.{CountryCodeToCountryInfoName(countryCode)}, mobilePhoneNumber.Country);" + s_lF);
        writer.Write($"        Assert.{(hints.Contains('P') ? "True" : "False")}(mobilePhoneNumber.IsPager);" + s_lF);
        writer.Write($"        Assert.{(hints.Contains('V') ? "True" : "False")}(mobilePhoneNumber.IsVirtual);" + s_lF);

        if (allDataLinesHaveNationalDestinationCode)
        {
            writer.Write("        Assert.Equal(NationalDestinationCode, mobilePhoneNumber.NationalDestinationCode);" + s_lF);
        }
        else
        {
            writer.Write("        Assert.Null(mobilePhoneNumber.NationalDestinationCode);" + s_lF);
        }

        writer.Write("        Assert.Equal(subscriberNumber, mobilePhoneNumber.SubscriberNumber);" + s_lF);
        writer.Write("    }" + s_lF);
    }

    private static void WriteNonGeoTests(string countryCode, StreamWriter writer, IEnumerable<CountryNumberDataLine> dataLines)
    {
        foreach (var group in dataLines.Where(x => x.Hints.Length == 0).GroupBy(x => x.NationalDestinationCode?.Length > 0 ? x.NationalDestinationCode[0] : '\0'))
        {
            writer.Write(s_lF);
            writer.Write("    [Theory]" + s_lF);

            if (group.All(x => x.NationalDestinationCode?.Length > 0))
            {
                foreach (var inlineData in group.OrderBy(x => x.NationalDestinationCode).ThenBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
                {
                    writer.Write($"    [InlineData(\"{LookUpTrunkPrefix(countryCode)}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.NationalDestinationCode}\", \"{inlineData.SubscriberNumber}\")]" + s_lF);
                }

                writer.Write($"    public void Parse_Known_NonGeographicPhoneNumber_{group.Key}{new string([.. Enumerable.Repeat('X', group.First().NationalDestinationCode?.Length - 1 ?? 0)])}_NationalDestinationCode(string value, string NationalDestinationCode, string subscriberNumber)" + s_lF);
            }
            else
            {
                foreach (var inlineData in group.OrderBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
                {
                    writer.Write($"    [InlineData(\"{LookUpTrunkPrefix(countryCode)}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.SubscriberNumber}\")]" + s_lF);
                }

                writer.Write($"    public void Parse_Known_NonGeographicPhoneNumber(string value, string subscriberNumber)" + s_lF);
            }

            writer.Write("    {" + s_lF);
            writer.Write("        var parseResult = s_parser.Parse(value);" + s_lF);
            writer.Write("        parseResult.ThrowIfFailure();" + s_lF);
            writer.Write(s_lF);
            writer.Write("        var phoneNumber = parseResult.PhoneNumber;" + s_lF);
            writer.Write(s_lF);
            writer.Write("        Assert.NotNull(phoneNumber);" + s_lF);
            writer.Write("        Assert.IsType<NonGeographicPhoneNumber>(phoneNumber);" + s_lF);
            writer.Write(s_lF);
            writer.Write("        var nonGeographicPhoneNumber = (NonGeographicPhoneNumber)phoneNumber;" + s_lF);

            writer.Write($"        Assert.Equal(CountryInfo.{CountryCodeToCountryInfoName(countryCode)}, nonGeographicPhoneNumber.Country);" + s_lF);
            writer.Write("        Assert.False(nonGeographicPhoneNumber.IsDialledWithoutTrunkPrefix);" + s_lF);
            writer.Write("        Assert.False(nonGeographicPhoneNumber.IsDomesticOnly);" + s_lF);
            writer.Write("        Assert.False(nonGeographicPhoneNumber.IsFreephone);" + s_lF);
            writer.Write("        Assert.False(nonGeographicPhoneNumber.IsMachineToMachine);" + s_lF);
            writer.Write("        Assert.False(nonGeographicPhoneNumber.IsPremiumRate);" + s_lF);
            writer.Write("        Assert.False(nonGeographicPhoneNumber.IsSharedCost);" + s_lF);

            if (group.All(x => x.NationalDestinationCode?.Length > 0))
            {
                writer.Write("        Assert.Equal(NationalDestinationCode, nonGeographicPhoneNumber.NationalDestinationCode);" + s_lF);
            }
            else
            {
                writer.Write("        Assert.Null(nonGeographicPhoneNumber.NationalDestinationCode);" + s_lF);
            }

            writer.Write("        Assert.Equal(subscriberNumber, nonGeographicPhoneNumber.SubscriberNumber);" + s_lF);
            writer.Write("    }" + s_lF);
        }

        WriteNonGeoHintTests(countryCode, writer, dataLines);
    }

    private static void WriteNonGeoHintTests(
        string countryCode,
        StreamWriter writer,
        IEnumerable<CountryNumberDataLine> dataLines)
    {
        foreach (var hintGroup in dataLines
            .Where(x => x.Hints.Length > 0)
            .GroupBy(x => new string(x.Hints))
            .OrderBy(x => x.Key))
        {
            var hints = hintGroup.Key.ToCharArray();
            var methodSuffix = string.Concat(hints.Select(GetNonGeoHintMethodSuffix));
            WriteNonGeoHintTest(countryCode, writer, [.. hintGroup], hints, methodSuffix);
        }
    }

    private static void WriteNonGeoHintTest(
        string countryCode,
        StreamWriter writer,
        List<CountryNumberDataLine> hintDataLines,
        char[] hints,
        string methodSuffix)
    {
        var trunkPrefix = hints.Contains('W') ? string.Empty : LookUpTrunkPrefix(countryCode);

        writer.Write(s_lF);
        writer.Write("    [Theory]" + s_lF);

        if (hintDataLines.All(x => x.NationalDestinationCode?.Length > 0))
        {
            foreach (var inlineData in hintDataLines.OrderBy(x => x.NationalDestinationCode).ThenBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
            {
                writer.Write($"    [InlineData(\"{trunkPrefix}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.NationalDestinationCode}\", \"{inlineData.SubscriberNumber}\")]" + s_lF);
            }

            writer.Write($"    public void Parse_Known_NonGeographicPhoneNumber_{methodSuffix}(string value, string NationalDestinationCode, string subscriberNumber)" + s_lF);
        }
        else
        {
            foreach (var inlineData in hintDataLines.OrderBy(x => x.SubscriberNumber.Length).ThenBy(x => x.SubscriberNumber))
            {
                writer.Write($"    [InlineData(\"{trunkPrefix}{inlineData.NationalDestinationCode}{inlineData.SubscriberNumber}\", \"{inlineData.SubscriberNumber}\")]" + s_lF);
            }

            writer.Write($"    public void Parse_Known_NonGeographicPhoneNumber_{methodSuffix}(string value, string subscriberNumber)" + s_lF);
        }

        writer.Write("    {" + s_lF);
        writer.Write("        var parseResult = s_parser.Parse(value);" + s_lF);
        writer.Write("        parseResult.ThrowIfFailure();" + s_lF);
        writer.Write(s_lF);
        writer.Write("        var phoneNumber = parseResult.PhoneNumber;" + s_lF);
        writer.Write(s_lF);
        writer.Write("        Assert.NotNull(phoneNumber);" + s_lF);
        writer.Write("        Assert.IsType<NonGeographicPhoneNumber>(phoneNumber);" + s_lF);
        writer.Write(s_lF);
        writer.Write("        var nonGeographicPhoneNumber = (NonGeographicPhoneNumber)phoneNumber;" + s_lF);

        writer.Write($"        Assert.Equal(CountryInfo.{CountryCodeToCountryInfoName(countryCode)}, nonGeographicPhoneNumber.Country);" + s_lF);
        writer.Write($"        Assert.{(hints.Contains('W') ? "True" : "False")}(nonGeographicPhoneNumber.IsDialledWithoutTrunkPrefix);" + s_lF);
        writer.Write($"        Assert.{(hints.Contains('D') ? "True" : "False")}(nonGeographicPhoneNumber.IsDomesticOnly);" + s_lF);
        writer.Write($"        Assert.{(hints.Contains('F') ? "True" : "False")}(nonGeographicPhoneNumber.IsFreephone);" + s_lF);
        writer.Write($"        Assert.{(hints.Contains('M') ? "True" : "False")}(nonGeographicPhoneNumber.IsMachineToMachine);" + s_lF);
        writer.Write($"        Assert.{(hints.Contains('R') ? "True" : "False")}(nonGeographicPhoneNumber.IsPremiumRate);" + s_lF);
        writer.Write($"        Assert.{(hints.Contains('S') ? "True" : "False")}(nonGeographicPhoneNumber.IsSharedCost);" + s_lF);

        if (hintDataLines.All(x => x.NationalDestinationCode?.Length > 0))
        {
            writer.Write("        Assert.Equal(NationalDestinationCode, nonGeographicPhoneNumber.NationalDestinationCode);" + s_lF);
        }
        else
        {
            writer.Write("        Assert.Null(nonGeographicPhoneNumber.NationalDestinationCode);" + s_lF);
        }

        writer.Write("        Assert.Equal(subscriberNumber, nonGeographicPhoneNumber.SubscriberNumber);" + s_lF);
        writer.Write("    }" + s_lF);
    }

    private static string GetMobileHintMethodSuffix(char hint) =>
        hint switch
        {
            'P' => "Pager",
            'V' => "Virtual",
            _ => throw new NotSupportedException($"Unsupported mobile hint '{hint}'."),
        };

    private static string GetNonGeoHintMethodSuffix(char hint) =>
        hint switch
        {
            'D' => "DomesticOnly",
            'F' => "Freephone",
            'M' => "MachineToMachine",
            'R' => "PremiumRate",
            'S' => "SharedCost",
            'W' => "DialledWithoutTrunkPrefix",
            _ => throw new NotSupportedException($"Unsupported non-geographic hint '{hint}'."),
        };
}
