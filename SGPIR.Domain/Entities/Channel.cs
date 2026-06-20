namespace SGPIR.Domain.Entities
{
    public record Channel:BaseEntity
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Descrition { get; set; }
    }
}
