using BlazorApp.Infrastructure;
using System.Reflection;
using Xunit;

namespace BlazorApp.Tests;

public sealed class AppAccountAuthenticatorTests
{
    private const string Password = "Resp0ndent$!";
    private const string Argon2idHash = "$argon2id$v=19$m=65536,t=3,p=4$houjD7DiEbhD7emm7tANLw$Oclspd3hlIdQON0cEh35VOQkWrnms28WgKWoJHKnwLw";

    [Theory]
    [InlineData(Argon2idHash)]
    [InlineData("\"$argon2id$v=19$m=65536,t=3,p=4$houjD7DiEbhD7emm7tANLw$Oclspd3hlIdQON0cEh35VOQkWrnms28WgKWoJHKnwLw\"")]
    public void VerifyPassword_AcceptsMongoArgon2idHash(string encodedHash)
    {
        Assert.True(InvokeVerifyPassword(Password, encodedHash));
    }

    [Fact]
    public void VerifyPassword_RejectsIncorrectPassword()
    {
        Assert.False(InvokeVerifyPassword("not-the-password", Argon2idHash));
    }

    private static bool InvokeVerifyPassword(string password, string encodedHash)
    {
        var method = typeof(AppAccountAuthenticator).GetMethod(
            "VerifyPassword",
            BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);

        return (bool)method.Invoke(null, [password, encodedHash])!;
    }
}
