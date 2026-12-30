namespace RepLog.Application.Auth;

public record RegisterRequest(string Email, string DisplayName, string Password);
public record LoginRequest(string Email, string Password);

public record UserResponse(Guid Id, string Email, string DisplayName);
public record LoginResponse(string AccessToken, UserResponse User);

public class EmailAlreadyTakenException() : Exception("This email is already registered.");
public class InvalidCredentialsException() : Exception("Email or password is incorrect.");