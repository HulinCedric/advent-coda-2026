using FluentAssertions;

namespace GQS.Tests;

public class ReportShould
{
    private const string TwentyFive = "*00";
    private const string Five = "*0";
    private const string CorruptedLine = "🎄";

    [Fact]
    public void Compute_the_average_of_valid_GQS_values()
    {
        var lines = new[] { TwentyFive, CorruptedLine, Five };

        var report = Report.From(lines);

        report.Average.Should().Be(15m);
    }

    [Fact]
    public void Compute_an_average_of_zero_when_no_line_is_valid()
    {
        var lines = new[] { CorruptedLine };

        var report = Report.From(lines);

        report.Average.Should().Be(0m);
    }

    [Fact]
    public void List_the_lines_to_fix_with_their_number()
    {
        var lines = new[] { TwentyFive, CorruptedLine, Five };

        var report = Report.From(lines);

        report.LinesToFix.Should().BeEquivalentTo([new Report.LineToFix(2, CorruptedLine)]);
    }

    [Fact]
    public void List_the_lines_to_fix_even_when_no_line_is_valid()
    {
        var lines = new[] { CorruptedLine };

        var report = Report.From(lines);

        report.LinesToFix.Should().BeEquivalentTo([new Report.LineToFix(1, CorruptedLine)]);
    }

    [Fact]
    public Task Print_the_average_and_the_lines_to_fix()
    {
        var lines = new[] { TwentyFive, "🎄abc", Five, "☃❄1" };

        var report = Report.From(lines);

        return Verify(report.Print());
    }

    [Fact]
    public Task Print_the_report_of_the_GQS_file()
    {
        var lines = File.ReadAllLines("gqs.txt");

        var report = Report.From(lines);

        return Verify(report.Print());
    }
}