using RepLog.Domain.Entities;

namespace RepLog.Application.Auth
{
    public class AuthService(IUserRepository user, IPasswordHasher hasher, ITokenService token)
    {
        public const int PasswordMinLength = 8;

        public async Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
        {
            if ( String.IsNullOrWhiteSpace(request.Password) || request.Password.Length < PasswordMinLength)
            {
                throw new ArgumentException($"Password cannot be smaller than {PasswordMinLength} characters.", nameof(request.Password));
            }

            var hashPassword = hasher.Hash(request.Password);

            var newUser = new User(request.Email,request.DisplayName, hashPassword);

            if (await user.EmailExistsAsync(newUser.Email, ct)) { throw new EmailAlreadyTakenException(); }

            await user.AddAsync(newUser, ct);

            return new UserResponse(newUser.Id, newUser.Email, newUser.DisplayName);
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            var existingUser = await user.GetByEmailAsync(User.NormalizeEmail(request.Email), ct);

            if (existingUser == null || !hasher.Verify(request.Password, existingUser.PasswordHash)) 
            {
                throw new InvalidCredentialsException(); 
            }

            var userToken = token.CreateAccessToken(existingUser);

            return new LoginResponse(userToken, new UserResponse(existingUser.Id, existingUser.Email, existingUser.DisplayName));
        }
    }
}
