namespace Core.Domain.Entities
{
    public class Item
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Sku { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public decimal UnitPrice { get; private set; }

        private Item() { } // EF
        public Item(string sku, string name, decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("SKU required");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required");
            if (unitPrice < 0) throw new ArgumentException("Price must be >= 0");

            Sku = sku;
            Name = name;
            UnitPrice = unitPrice;
        }
    }
}
