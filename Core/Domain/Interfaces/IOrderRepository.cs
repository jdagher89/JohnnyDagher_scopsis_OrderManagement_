using Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<OrderHeader?> GetAsync(Guid id, CancellationToken ct = default);
        Task<OrderHeader> AddAsync(OrderHeader header, CancellationToken ct = default);
        Task<IReadOnlyList<OrderHeader>> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default);
        Task<IReadOnlyList<OrderHeader>> ListAsync(CancellationToken ct = default);
    }
}
