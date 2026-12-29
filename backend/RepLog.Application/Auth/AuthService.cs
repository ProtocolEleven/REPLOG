using RepLog.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using static RepLog.Application.Auth.AuthContracts;

namespace RepLog.Application.Auth
{
    public class AuthService(IUserRepository user, IPasswordHasher hasher)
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
    }
}
