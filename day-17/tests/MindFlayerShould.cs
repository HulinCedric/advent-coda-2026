using FluentAssertions;

namespace Detector.Tests;

public class MindFlayerDetectorTests
{
    private readonly MindFlayerDetector _detector = new();

    [Fact]
    public void Should_reject_null() => _detector.IsMindFlayerSignal(null).Should().BeFalse();

    [Fact]
    public void Should_reject_blank() => _detector.IsMindFlayerSignal("").Should().BeFalse();


    [Fact]
    public void Should_reject_empty_signal() => _detector.IsMindFlayerSignal("UD-ABCDEF").Should().BeFalse();

    [Fact]
    public void Should_reject_without_prefix() => _detector.IsMindFlayerSignal("XX-ABC123").Should().BeFalse();

    [Fact]
    public void Should_detect_strong_signal() => _detector.IsMindFlayerSignal("UD-ZZZZZZ").Should().BeTrue();

    [Fact]
    public void Should_detect_strong_signal2() => _detector.IsMindFlayerSignal("UD-ZZZZZZ").Should().BeTrue();

    [Fact]
    public void Should_reject_weak_signal() => _detector.IsMindFlayerSignal("UD-A1").Should().BeFalse();

    [Fact]
    public void Should_accept_mixed_signal_with_even_energy()
        => _detector.IsMindFlayerSignal("UD-A1A1A1").Should().BeTrue();

    [Fact]
    public void Should_reject_mixed_signal_with_odd_energy()
        => _detector.IsMindFlayerSignal("UD-A1A1A2").Should().BeFalse();

    [Fact]
    public void Should_accept_high_digit_energy() => _detector.IsMindFlayerSignal("UD-999999").Should().BeTrue();

    [Fact]
    public void Should_accept_high() => _detector.IsMindFlayerSignal("UD-11#99190").Should().BeTrue();

    [Fact]
    public void Should_not_accept()
        => _detector.IsMindFlayerSignal("UD-!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!").Should().BeFalse();

    [Fact]
    public void Should_reject_invalid_char() => _detector.IsMindFlayerSignal("UD-ABC$12").Should().BeFalse();
}