using Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface IItemRepository
    {
        Task<Item?> GetAsync(Guid id, CancellationToken ct = default);
        Task<List<Item>> ListAsync(CancellationToken ct = default);
    }
}
