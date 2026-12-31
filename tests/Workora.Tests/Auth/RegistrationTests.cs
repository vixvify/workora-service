using Workora.Application.Auth.Validation;

namespace Workora.Tests.Auth;

public sealed class RegistrationTests
{
    [Theory]
    [InlineData("1234567", false)]
    [InlineData("12345678", true)]
    [InlineData("abcdef😀", false)]
    [InlineData("abcdefg😀", true)]
    [InlineData("        ", false)]
    public void PasswordCountsUnicodeCharacters(string password, bool valid) =>
        Assert.Equal(valid, AuthValueSchemas.IsRegistrationPassword(password));

    [Fact]
    public void PasswordLengthIsBounded()
    {
        Assert.True(AuthValueSchemas.IsRegistrationPassword(new string('a', 128)));
        Assert.False(AuthValueSchemas.IsRegistrationPassword(new string('a', 129)));
    }
}
