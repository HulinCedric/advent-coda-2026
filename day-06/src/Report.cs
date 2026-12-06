using System.Globalization;
using LanguageExt;
using static LanguageExt.Prelude;

namespace GQS;

public sealed record Report(decimal Average, Seq<Report.LineToFix> LinesToFix)
{
    public static Report From(string[] lines)
    {
        var parsedLines = Parse(lines);

        return new Report(AverageOfValidValues(parsedLines), LinesToFixAmong(parsedLines));
    }

    public string Print()
        => $"""
            ✅ Moyenne des GQS valides : {Average.ToString("0.0", CultureInfo.InvariantCulture)}

            {LinesToFix.Count} lignes à corriger :
            {string.Join('\n', LinesToFix.Map(line => line.Print()))}
            """;

    private static Seq<ParsedLine> Parse(string[] lines)
        => toSeq(lines)
            .Map((content, index) => new ParsedLine(
                Number: index + 1,
                Content: content,
                Value: content.ToDecimal()));

    private static decimal AverageOfValidValues(Seq<ParsedLine> parsedLines)
        => parsedLines.Map(line => line.Value).Somes().Kind().Average();

    private static Seq<LineToFix> LinesToFixAmong(Seq<ParsedLine> parsedLines)
        => parsedLines
            .Filter(line => line.Value.IsNone)
            .Map(line => new LineToFix(line.Number, line.Content));

    public sealed record LineToFix(int Number, string Content)
    {
        public string Print() => $"    Ligne {Number} : {Content}";
    }

    private sealed record ParsedLine(int Number, string Content, Option<decimal> Value);
}