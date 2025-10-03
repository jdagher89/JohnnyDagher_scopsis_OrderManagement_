namespace Application.DTOs.Customer
{
    public class CustomerDTOs
    {
        public record CustomerRequest(string Name, string Email, string Password, string MobileNumber);
        public record CustomerResponse(Guid UserId, string Name, string Email, string MobileNumber);
    }

}
