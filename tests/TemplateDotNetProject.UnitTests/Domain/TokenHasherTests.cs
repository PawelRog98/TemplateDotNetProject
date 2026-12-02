using FluentAssertions;
using TemplateDotNetProject.Domain.Abstractions;
using Xunit;

namespace TemplateDotNetProject.UnitTests.Domain;

public class TokenHasherTests
{
    [Fact]
    public void Hash_is_deterministic_and_hex_sha256()
    {
        var first = TokenHasher.Hash("refresh-token");
        var second = TokenHasher.Hash("refresh-token");

        first.Should().Be(second);
        first.Should().HaveLength(64);
        first.Should().MatchRegex("^[0-9A-F]{64}$");
    }

    [Fact]
    public void Verification_codes_are_six_digits()
    {
        var code = TokenHasher.NewVerificationCode();

        code.Should().HaveLength(6);
        code.Should().MatchRegex("^[0-9]{6}$");
    }

    [Fact]
    public void Refresh_tokens_are_url_safe_and_unique()
    {
        var first = TokenHasher.NewRefreshToken();
        var second = TokenHasher.NewRefreshToken();

        first.Should().NotBe(second);
        first.Should().NotContain("+");
        first.Should().NotContain("/");
        first.Should().NotContain("=");
    }
}
