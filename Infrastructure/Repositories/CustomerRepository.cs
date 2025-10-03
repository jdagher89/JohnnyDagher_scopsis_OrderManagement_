using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _db;
        public CustomerRepository(AppDbContext db) => _db = db;

        public Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => _db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);

        public Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default)
            => _db.Customers.FirstOrDefaultAsync(c => c.Email == email, ct);

        public async Task<Customer> AddAsync(Customer customer, CancellationToken ct = default)
        {
            var e = await _db.Customers.AddAsync(customer, ct);
            return e.Entity;
        }
        public Task<List<Customer>> ListAsync(CancellationToken ct = default)
    => _db.Customers.ToListAsync(ct);
    }
}
