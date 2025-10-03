using Core.Domain.Entities;
using Core.Domain.Interfaces;
using static Application.DTOs.Order.OrderDTOs;

namespace Application.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orders;
        private readonly ICustomerRepository _customers;
        private readonly IItemRepository _items;
        private readonly IUnitOfWork _uow;

        public OrderService(IOrderRepository orders, ICustomerRepository customers, IItemRepository items, IUnitOfWork uow)
        {
            _orders = orders;
            _customers = customers;
            _items = items;
            _uow = uow;
        }

        public async Task<OrderHeaderResponse> CreateAsync(CreateOrderHeaderRequest req, CancellationToken ct = default)
        {
            if (req.Lines is null || req.Lines.Count == 0)
                throw new ArgumentException("Order must contain at least one line");

            var customer = await _customers.GetByIdAsync(req.CustomerId, ct);
            if (customer is null) throw new ArgumentException("Customer not found");

            var header = new OrderHeader(req.CustomerId,req.UserId);

            foreach (var lineDto in req.Lines)
            {
                var item = await _items.GetAsync(lineDto.ItemId, ct);
                if (item is null) throw new ArgumentException($"Item {lineDto.ItemId} not found");

                var line = new OrderLine(lineDto.ItemId, lineDto.Quantity, lineDto.UnitPrice,req.UserId);
                header.AddLine(line);
            }

            await _orders.AddAsync(header, ct);
            await _uow.SaveChangesAsync(ct);

            return ToResponse(header);
        }

        public async Task<OrderHeaderResponse?> GetAsync(Guid id, CancellationToken ct = default)
        {
            var header = await _orders.GetAsync(id, ct);
            return header is null ? null : ToResponse(header);
        }

        private static OrderHeaderResponse ToResponse(OrderHeader h) =>
            new(
                h.Id,
                h.CustomerId,
                h.Customer.Name,
                h.CreatedUtc,
                h.TotalAmount,
                h.TotalQuantity,
                h.Lines.Select(l => new OrderLineResponse(l.ItemId, l.Item.Name, l.Quantity, l.UnitPrice,l.LineTotal)).ToList());

        public async Task<IReadOnlyList<OrderHeaderResponse>> GetByCustomerAsync(Guid customerId, CancellationToken ct = default)
        {
            var customer = await _customers.GetByIdAsync(customerId, ct);
            if (customer is null) throw new ArgumentException("Customer not found");

            var orders = await _orders.GetByCustomerIdAsync(customerId, ct);
            return orders.Select(ToResponse).ToList();
        }

        public async Task<IReadOnlyList<OrderHeaderResponse>> GetAllAsync(CancellationToken ct = default)
        {
            var orders = await _orders.ListAsync(ct);
            return orders.Select(ToResponse).ToList();
        }
    }
}
