using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) => _db = db;

        public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => _db.Users.FirstOrDefaultAsync(c => c.Id == id, ct);

        public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
            => _db.Users.FirstOrDefaultAsync(c => c.Email == email, ct);

        public async Task<User> AddAsync(User user, CancellationToken ct = default)
        {
            var e = await _db.Users.AddAsync(user, ct);
            return e.Entity;
        }
        public Task<List<User>> ListAsync(CancellationToken ct = default)
    => _db.Users.ToListAsync(ct);
    }
}
