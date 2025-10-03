using Core.Domain.Entities;
using Core.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ErrorLogService
    {
        private readonly IErrorLogRepository _errorLogs;
        private readonly IUnitOfWork _uow;

        public ErrorLogService(IErrorLogRepository errorLogs, IUnitOfWork uow)
        {
            _errorLogs = errorLogs;
            _uow = uow;
        }

        public async Task LogAsync(string path, string message, string? details = null, CancellationToken ct = default)
        {
            var log = new ErrorLog
            {
                Path = path,
                Message = message,
                Details = details
            };

            await _errorLogs.AddAsync(log, ct);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task<IReadOnlyList<ErrorLog>> GetAllAsync(CancellationToken ct = default)
        {
            return await _errorLogs.GetAllAsync(ct);
        }
    }
}
