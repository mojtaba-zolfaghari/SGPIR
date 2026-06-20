namespace SGPIR.Domain.Entities
{
    public record User:BaseEntity
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Family { get; set; }
    }
}
