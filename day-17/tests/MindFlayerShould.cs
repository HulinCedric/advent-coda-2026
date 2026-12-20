using FluentAssertions;

namespace Detector.Tests;

public class MindFlayerDetectorTests
{
    private readonly MindFlayerDetector _detector = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Should_reject_empty(string? signal) => _detector.IsMindFlayerSignal(signal).Should().BeFalse();

    [Fact]
    public void Should_reject_without_prefix() => _detector.IsMindFlayerSignal("XX-ABC123").Should().BeFalse();

    [Fact]
    public void Should_reject_payload_shorter_than_six_characters()
        => _detector.IsMindFlayerSignal("UD-ZZZZZ").Should().BeFalse();

    [Theory]
    [InlineData("UD-ZZZZZZ")]
    [InlineData("UD-ZZZVA!")]
    public void Should_detect_strong_signal(string signal) => _detector.IsMindFlayerSignal(signal).Should().BeTrue();

    [Fact]
    public void Should_reject_signal_drained_below_zero_even_if_it_recovers()
        => _detector.IsMindFlayerSignal("UD-!ZZZZZ").Should().BeFalse();

    [Fact]
    public void Should_reject_letters_only_signal_even_with_a_drain()
        => _detector.IsMindFlayerSignal("UD-EE!AAA").Should().BeFalse();

    [Theory]
    [InlineData("UD-A1")]
    [InlineData("UD-555411")]
    [InlineData("UD-000000")]
    [InlineData("UD-!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!")]
    public void Should_reject_weak_signal(string signal) => _detector.IsMindFlayerSignal(signal).Should().BeFalse();

    [Theory]
    [InlineData("UD-##########")]
    public void Should_reject_too_strong_signal(string signal)
        => _detector.IsMindFlayerSignal(signal).Should().BeFalse();

    [Theory]
    [InlineData("UD-A1A1A1")]
    [InlineData("UD-E5!!00")]
    [InlineData("UD-A1#000")]
    public void Should_accept_mixed_signal_with_even_energy(string signal)
        => _detector.IsMindFlayerSignal(signal).Should().BeTrue();

    [Theory]
    [InlineData("UD-A1A1A2")]
    [InlineData("UD-E5!000")]
    public void Should_reject_mixed_signal_with_odd_energy(string signal)
        => _detector.IsMindFlayerSignal(signal).Should().BeFalse();

    [Theory]
    [InlineData("UD-999999")]
    [InlineData("UD-994000")]
    [InlineData("UD-11#999")]
    public void Should_accept_high_digit_energy(string signal) => _detector.IsMindFlayerSignal(signal).Should().BeTrue();

    [Fact]
    public void Should_accept_high() => _detector.IsMindFlayerSignal("UD-11#99190").Should().BeTrue();

    [Theory]
    [InlineData("UD-ABC$12")]
    [InlineData("UD-$999999")]
    [InlineData("UD-ÉAAAAA")]
    [InlineData("UD-\u066311111")]
    public void Should_reject_invalid_char(string signal) => _detector.IsMindFlayerSignal(signal).Should().BeFalse();
}