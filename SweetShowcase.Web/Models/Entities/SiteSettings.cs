namespace SweetShowcase.Web.Models.Entities
{
    public class SiteSettings
    {
        public int Id { get; set; }
        public string? SiteName { get; set; }
        public string? LogoUrl { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? Address { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? FooterText { get; set; }
    }
}
