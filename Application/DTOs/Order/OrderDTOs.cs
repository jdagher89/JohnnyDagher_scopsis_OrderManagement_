namespace Application.DTOs.Order
{
    public class OrderDTOs
    {
        public record OrderLineDto(Guid ItemId,int Quantity, decimal UnitPrice);

        public record CreateOrderHeaderRequest(Guid CustomerId,Guid UserId, List<OrderLineDto> Lines);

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

        public record OrderResponse(
            int Id,
            DateTime OrderDate,
            string Status,
            decimal TotalAmount,
            List<OrderLineResponse> Lines
        );
    }
}
