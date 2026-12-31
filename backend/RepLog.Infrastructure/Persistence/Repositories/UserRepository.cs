using Microsoft.EntityFrameworkCore;
using RepLog.Application.Auth;
using RepLog.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepLog.Infrastructure.Persistence.Repositories
{
    public class UserRepository(RepLogDbContext dbContext) : IUserRepository
    {
        public async Task AddAsync(User user, CancellationToken ct = default)
        {
            dbContext.Users.Add(user);

            await dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            return await dbContext.Users.AnyAsync(u => u.Email == email, ct);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            return await dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
        }
    }
}
