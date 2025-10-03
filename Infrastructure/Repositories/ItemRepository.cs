using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly AppDbContext _db;
        public ItemRepository(AppDbContext db) => _db = db;

        public Task<Item?> GetAsync(Guid id, CancellationToken ct = default) =>
            _db.Set<Item>().FirstOrDefaultAsync(i => i.Id == id, ct);

        public Task<Item?> GetBySkuAsync(string sku, CancellationToken ct = default) =>
            _db.Set<Item>().FirstOrDefaultAsync(i => i.Sku == sku, ct);

        public Task<List<Item>> ListAsync(CancellationToken ct = default) =>
            _db.Set<Item>().ToListAsync(ct);

        public async Task<Item> AddAsync(Item item, CancellationToken ct = default)
        {
            var e = await _db.Set<Item>().AddAsync(item, ct);
            return e.Entity;
        }
    }
}
