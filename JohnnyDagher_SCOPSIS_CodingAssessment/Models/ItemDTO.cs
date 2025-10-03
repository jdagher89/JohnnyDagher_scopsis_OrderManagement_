namespace JohnnyDagher_SCOPSIS_CodingAssessment.Models
{
    public class ItemDTO
    {
        public record ItemDto(Guid Id, string Sku, string Name, decimal Price);
    }
}
