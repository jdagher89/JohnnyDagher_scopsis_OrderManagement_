

using Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Customer> AddAsync(Customer customer, CancellationToken ct = default);
        Task<List<Customer>> ListAsync(CancellationToken ct = default);
    }
}
