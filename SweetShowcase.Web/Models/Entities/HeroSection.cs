namespace SweetShowcase.Web.Models.Entities
{
    public class HeroSection
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public string? BackgroundImageUrl { get; set; }
        public string? MobileBackgroundImageUrl { get; set; }
        public string? CtaText { get; set; }
        public string? CtaLink { get; set; }
    }
}
