using SweetShowcase.Web.Models.Entities;

namespace SweetShowcase.Web.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public HeroSection? HeroSection { get; set; }
        public AboutSection? AboutSection { get; set; }
        public List<Sweet> FeaturedSweets { get; set; } = new();
    }
}
