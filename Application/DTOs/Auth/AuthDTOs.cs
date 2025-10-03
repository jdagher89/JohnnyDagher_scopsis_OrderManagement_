namespace Application.DTOs.Auth
{
    public class AuthDTOs
    {
        public record RegisterRequest(string Name, string Email, string Password);
        public record RegisterResponse(Guid UserId, string Name, string Email);
        public record LoginRequest(string Email, string Password);
        public record LoginResponse(Guid UserId, string Name, string Email);
    }
}
