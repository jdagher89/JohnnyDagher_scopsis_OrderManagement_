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
    public class ErrorLogRepository : IErrorLogRepository
    {
        private readonly AppDbContext _db;

        public ErrorLogRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(ErrorLog log, CancellationToken ct = default)
        {
            await _db.ErrorLogs.AddAsync(log, ct);
        }
        public async Task<IReadOnlyList<ErrorLog>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.ErrorLogs
                .OrderByDescending(e => e.CreatedUtc)
                .ToListAsync(ct);
        }
    }
}
