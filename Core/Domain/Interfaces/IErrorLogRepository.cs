using Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Interfaces
{

    public interface IErrorLogRepository
    {
        Task AddAsync(ErrorLog log, CancellationToken ct = default);
        Task<IReadOnlyList<ErrorLog>> GetAllAsync(CancellationToken ct = default);
    }
}
