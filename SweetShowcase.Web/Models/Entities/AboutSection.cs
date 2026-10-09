namespace SweetShowcase.Web.Models.Entities
{
    public class AboutSection
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; } // Markdown
        public string? ImageUrl { get; set; }
    }
}
