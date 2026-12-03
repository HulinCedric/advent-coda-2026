using System.Security.Cryptography;
using FluentAssertions;

namespace Day03.Tests;

public class BackupScriptShould
{
    private const string FingerprintOfTheDeliveredScript = "f708261765d34bbfeb37b4187d9dfcb098b4df953e1ce0cdfe3a1b0760ade719";

    [Fact]
    public void Stay_Untouched()
        => Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes("backup.sh")))
            .Should()
            .Be(FingerprintOfTheDeliveredScript, "the statement forbids modifying backup.sh");
}