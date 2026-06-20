namespace SGPIR.Domain.Entities
{
    public record Company:BaseEntity
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
