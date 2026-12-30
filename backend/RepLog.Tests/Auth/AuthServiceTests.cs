using RepLog.Application.Auth;

namespace RepLog.Tests.Auth;

public class AuthServiceTest
{
    private readonly FakeUserRepository _users = new();
    private readonly AuthService _auth;

    public AuthServiceTest() => _auth = new AuthService(_users, new FakePasswordHasher(), new FakeTokenService());

    [Fact]
    public async Task Register_saves_user_with_hashed_password()
    {
        await _auth.RegisterAsync(new RegisterRequest("deepak@mail.com", "Deepak", "correct-horse"));

        var saved = Assert.Single(_users.Users);
        Assert.Equal("hashed:correct-horse", saved.PasswordHash);
    }

    [Theory]
    [InlineData("")]
    [InlineData("short")]
    [InlineData("        ")]
    public async Task Register_rejects_invalid_password(string password)
    {
        var request = new RegisterRequest("deeepak@mail.com", "Deepak", password);

        await Assert.ThrowsAsync<ArgumentException>(() => _auth.RegisterAsync(request));

        Assert.Empty(_users.Users);
    }

    [Fact]
    public async Task Register_rejects_email_already_taken()
    {
        await _auth.RegisterAsync(new RegisterRequest("deepak@mail.com", "Deepak", "correct-horse"));

        await Assert.ThrowsAsync<EmailAlreadyTakenException>(() => _auth.RegisterAsync(new RegisterRequest("deepak@mail.com", "Deepak", "correct-horse")));

    }

    [Fact]
    public async Task Login_returns_token()
    {
        await _auth.RegisterAsync(new RegisterRequest("deepak@gmail.com", "Deepak", "HelloMoto"));

        var response = await _auth.LoginAsync(new LoginRequest("deepak@gmail.com", "HelloMoto"));

        Assert.Equal("token-for:deepak@gmail.com", response.AccessToken);

        Assert.Equal("deepak@gmail.com", response.User.Email);

    }

    [Fact]
    public async Task Login_rejects_wrong_password()
    {
        await _auth.RegisterAsync(new RegisterRequest("deepak@gmail.com", "Deepak", "HelloMoto"));

        await Assert.ThrowsAsync<InvalidCredentialsException>(() => _auth.LoginAsync(new LoginRequest("Deepak@gmail.com", "MotoHello")));

    }

    [Fact]
    public async Task Login_rejects_unknown_email()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(() => _auth.LoginAsync(new LoginRequest("Deepak@gmail.com", "MotoHello")));

    }
}