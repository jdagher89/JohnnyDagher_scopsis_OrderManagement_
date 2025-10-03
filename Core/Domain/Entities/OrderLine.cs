namespace Core.Domain.Entities
{
    public class OrderLine
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid OrderHeaderId { get; private set; }
        public Guid UserId { get; private set; }
        public OrderHeader OrderHeader { get; private set; } = null!;

        public Guid ItemId { get; private set; }
        public Item Item { get; private set; } = null!;

        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal LineTotal => UnitPrice * Quantity;

        private OrderLine() { } // EF

        public OrderLine(Guid itemId, int quantity, decimal unitPrice, Guid userId)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be > 0");
            if (unitPrice < 0) throw new ArgumentException("Price must be >= 0");
            ItemId = itemId;
            Quantity = quantity;
            UnitPrice = unitPrice;
            UserId = userId;
        }
    }
}
