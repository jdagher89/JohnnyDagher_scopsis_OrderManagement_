namespace JohnnyDagher_SCOPSIS_CodingAssessment.Models
{
    public class UserDTO
    {
        public record LoginResponse(Guid UserId, string Name, string Email);
    }
}
