using System.ComponentModel.DataAnnotations;

namespace JohnnyDagher_SCOPSIS_CodingAssessment.Models
{

    public class CreateOrderViewModel
    {
        public Guid CustomerId { get; set; }
        public Guid UserId { get; set; }

        public List<OrderLineViewModel> Lines { get; set; } = new();
    }

    public class OrderLineViewModel
    {
        public Guid ItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

}
