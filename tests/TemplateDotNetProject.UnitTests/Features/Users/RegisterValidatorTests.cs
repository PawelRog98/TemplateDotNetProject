using FluentAssertions;
using TemplateDotNetProject.Features.Users.Register;
using Xunit;

namespace TemplateDotNetProject.UnitTests.Features.Users;

public class RegisterValidatorTests
{
    private readonly Validator _validator = new();

    [Fact]
    public void Valid_request_passes()
    {
        var command = new Command(new RegisterRequest(
            "user@example.com",
            "Password-123!",
            "Password-123!",
            "user",
            "Test",
            "User"));

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Short_password_fails()
    {
        var command = new Command(new RegisterRequest(
            "user@example.com",
            "short",
            "short",
            "user",
            "Test",
            "User"));

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x =>
            x.PropertyName.EndsWith(nameof(RegisterRequest.Password)));
    }

    [Fact]
    public void Mismatched_passwords_fail()
    {
        var command = new Command(new RegisterRequest(
            "user@example.com",
            "Password-123!",
            "Password-456!",
            "user",
            "Test",
            "User"));

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x =>
            x.PropertyName.EndsWith(nameof(RegisterRequest.ConfirmPassword)));
    }
}
