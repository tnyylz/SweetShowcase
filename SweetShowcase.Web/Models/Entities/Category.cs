namespace SweetShowcase.Web.Models.Entities
{
    public class Category
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public int DisplayOrder { get; set; } = 0;
        
        // Navigation Property
        public ICollection<Sweet> Sweets { get; set; } = new List<Sweet>();
    }
}
