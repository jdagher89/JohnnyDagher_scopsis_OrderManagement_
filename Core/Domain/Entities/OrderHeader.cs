namespace Core.Domain.Entities
{
    public class OrderHeader
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid CustomerId { get; private set; }
        public Guid UserId { get; private set; }
        public DateTime CreatedUtc { get; private set; } = DateTime.UtcNow;

        private readonly List<OrderLine> _lines = new();
        public Customer Customer { get; private set; } = null!;
        public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();

        public decimal TotalAmount => _lines.Sum(l => l.LineTotal);
        public int TotalQuantity => _lines.Sum(l => l.Quantity);

        private OrderHeader() { } // EF
        public OrderHeader(Guid customerId,Guid userId)
        {
            CustomerId = customerId; UserId = userId;
        }

        public void AddLine(OrderLine line)
        {
            _lines.Add(line);
        }
    }
}
