using RepLog.Domain.Entities;
using RepLog.Domain.Enums;

namespace RepLog.Tests;

public class UserTest
{
    [Fact]
    public void Constructor_normalize_email()
    {
        var user = new User("  Deepak@gmail.com  ", "Deepak", "jigdsf8932@&*");

        Assert.Equal("deepak@gmail.com", user.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("deepakgmail.com")]
    public void Constructor_rejects_invalid_email(string email)
    {
        Assert.Throws<ArgumentException>(() => new User(email, "Deepak", "kfldas;fg89234"));
    }

    [Fact]
    public void Constructor_rejects_blank_password_hash()
    {
        Assert.Throws<ArgumentException>(() => new User("deepak@gmail.com", "Deepak", ""));

    }

    [Fact]
    public void New_user_defaults_to_kilogram()
    {
        var user = new User("  Deepak@gmail.com  ", "Deepak", "jigdsf8932@&*");

        Assert.Equal(WeightUnit.Kilogram, user.PreferredUnit);

    }
}
