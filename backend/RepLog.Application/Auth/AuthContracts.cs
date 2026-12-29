using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepLog.Application.Auth
{
    public class AuthContracts
    {
        public record RegisterRequest(string Email, string DisplayName, string Password);

        public record UserResponse(Guid Id, string Email, string DisplayName);

        public class EmailAlreadyTakenException() : Exception("This Email is already registered.");
    }
}
