namespace JohnnyDagher_SCOPSIS_CodingAssessment.Models
{
    public class OrderDTO
    {
        public record OrderLineDto(Guid ItemId, int Quantity, decimal UnitPrice);
        public record CreateOrderRequest(Guid CustomerId, List<OrderLineDto> Lines);
        public record OrderHeaderResponse(
      Guid Id,
      Guid CustomerId,
      string CustomerName,
      DateTime CreatedUtc,
      decimal TotalAmount,
      int TotalQuantity,
      List<OrderLineResponse> Lines);

        public record OrderLineResponse(
            Guid Id,
            string ItemName,
            int Quantity,
            decimal UnitPrice,
            decimal Total
        );
    }
    public class OrderLineInput
    {
        public Guid ItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
