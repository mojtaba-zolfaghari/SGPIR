namespace SGPIR.Domain.Entities
{
    public record SMS:BaseEntity
    {
        public long Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
    }
}
