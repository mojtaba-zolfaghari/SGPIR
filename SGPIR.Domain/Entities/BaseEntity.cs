namespace SGPIR.Domain.Entities
{
    public record BaseEntity
    {
        public DateTime CreationDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? Properties { get; set; }
    };
}
