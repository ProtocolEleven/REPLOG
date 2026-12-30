using RepLog.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepLog.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; } = null!;
        public string DisplayName { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public WeightUnit PreferredUnit { get; private set; } = WeightUnit.Kilogram;
        public DateTime CreatedAt { get; private set; }

        private User() { }

        public User(string email, string displayName, string passwordHash)
        {
            if (String.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password Hash is required.", nameof(passwordHash));

            Id = Guid.NewGuid();
            SetEmail(email);
            SetDisplayName(displayName);
            PasswordHash = passwordHash;
            CreatedAt = DateTime.UtcNow;
        }

        public void ChangePreferredUnit(WeightUnit unit) => PreferredUnit = unit;

        public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        public void SetDisplayName(string displayName)
        {
            if(String.IsNullOrWhiteSpace(displayName))
                throw new ArgumentException("Display name cannot be empty." ,nameof(displayName));

            var trimmed = displayName.Trim();
            if(trimmed.Length > 100)
                throw new ArgumentException("Display name cannot exceed 100 characters." ,nameof(displayName));

            DisplayName = trimmed;
        }

        public void SetEmail(string email)
        {
            if (String.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be Empty." ,nameof(email));

            var trimmedemail = email.Trim().ToLowerInvariant();
            if (trimmedemail.Length > 256)
                throw new ArgumentException("Email cannot exceed 256 characters.", nameof(email));

            if (!trimmedemail.Contains('@'))
                throw new ArgumentException("Email is not valid.", nameof(trimmedemail));

            var normalizedEmail = NormalizeEmail(trimmedemail);

            Email = normalizedEmail;
        }

    }
}
