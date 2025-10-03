using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;
        public OrderRepository(AppDbContext db) => _db = db;

        public Task<OrderHeader?> GetAsync(Guid id, CancellationToken ct = default)
            => _db.OrderHeaders.Include(h => h.Lines).ThenInclude(l => l.Item)
                .FirstOrDefaultAsync(h => h.Id == id, ct);

        public async Task<OrderHeader> AddAsync(OrderHeader header, CancellationToken ct = default)
        {
            var e = await _db.OrderHeaders.AddAsync(header, ct);
            return e.Entity;
        }
        public async Task<IReadOnlyList<OrderHeader>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default)
        {
            return await _db.OrderHeaders
                .Include(o => o.Customer)         // ✅ Load customer
                .Include(o => o.Lines)
                            .ThenInclude(l => l.Item)
                .Where(h => h.CustomerId == customerId)
                .OrderByDescending(h => h.CreatedUtc)
                .ToListAsync(ct);
        }
        public async Task<IReadOnlyList<OrderHeader>> ListAsync(CancellationToken ct = default)
        {
            return await _db.OrderHeaders
                 .Include(o => o.Customer)         // ✅ Load customer
                .Include(o => o.Lines)           // ✅ Load lines
            .ThenInclude(l => l.Item)
                .OrderByDescending(h => h.CreatedUtc)
                .ToListAsync(ct);
        }
    }
}
