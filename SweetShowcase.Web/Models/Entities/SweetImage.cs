namespace SweetShowcase.Web.Models.Entities
{
    public class SweetImage
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ImageUrl { get; set; } = string.Empty;
        public int DisplayOrder { get; set; } = 0;

        // Foreign Key
        public Guid SweetId { get; set; }
        
        // Navigation Property
        public Sweet? Sweet { get; set; }
    }
}
