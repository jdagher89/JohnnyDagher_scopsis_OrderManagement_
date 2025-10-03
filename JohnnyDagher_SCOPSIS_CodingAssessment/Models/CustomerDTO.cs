namespace JohnnyDagher_SCOPSIS_CodingAssessment.Models
{
    public class CustomerDTO
    {
        public record CustomerDto(Guid Id, string Name, string Email, string MobileNumber);
    }
}
