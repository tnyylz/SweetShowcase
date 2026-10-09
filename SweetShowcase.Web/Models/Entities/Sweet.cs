namespace SweetShowcase.Web.Models.Entities
{
    public class Sweet
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Slug { get; set; }
        public string? ShortDescription { get; set; }
        public string? DetailedDescription { get; set; } // Markdown
        public string? CoverImageUrl { get; set; }
        public int DisplayOrder { get; set; } = 0;
        public int ViewCount { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public Guid? CategoryId { get; set; }
        
        // Navigation Properties
        public Category? Category { get; set; }
        public ICollection<SweetImage> Images { get; set; } = new List<SweetImage>();
    }
}
