namespace Core.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string MobileNumber { get; private set; }

        // Navigation
        public ICollection<OrderHeader> Orders { get; private set; } = new List<OrderHeader>();

        public Customer(string name, string email, string mobileNumber)
        {
            Name = name;
            Email = email;
            MobileNumber = mobileNumber;
        }
    }
}
