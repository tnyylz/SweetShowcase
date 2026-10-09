using Microsoft.EntityFrameworkCore;
using SweetShowcase.Web.Models.Entities;

namespace SweetShowcase.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Sweet> Sweets { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<SweetImage> SweetImages { get; set; } = null!;
        public DbSet<HeroSection> HeroSections { get; set; } = null!;
        public DbSet<AboutSection> AboutSections { get; set; } = null!;
        public DbSet<SiteSettings> SiteSettings { get; set; } = null!;
        public DbSet<NavigationMenuItem> NavigationMenuItems { get; set; } = null!;
        public DbSet<DailyVisit> DailyVisits { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationships
            modelBuilder.Entity<Sweet>()
                .HasOne(s => s.Category)
                .WithMany(c => c.Sweets)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SweetImage>()
                .HasOne(si => si.Sweet)
                .WithMany(s => s.Images)
                .HasForeignKey(si => si.SweetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Data
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Sütlü Tatlılar", DisplayOrder = 1 },
                new Category { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Şerbetli Tatlılar", DisplayOrder = 2 },
                new Category { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Pastalar", DisplayOrder = 3 }
            );

            modelBuilder.Entity<SiteSettings>().HasData(
                new SiteSettings
                {
                    Id = 1,
                    SiteName = "Pudra Pastası",
                    ContactEmail = "iletisim@pudrapastasi.com",
                    ContactPhone = "0555 555 55 55",
                    Address = "Tatlı Sokak, Şeker Mahallesi No:1, İstanbul",
                    FooterText = "Sevgiyle hazırlanan, el yapımı tatlılarımız."
                }
            );

            modelBuilder.Entity<HeroSection>().HasData(
                new HeroSection
                {
                    Id = 1,
                    Title = "Ev Yapımı Lezzetlerin Büyülü Dünyası",
                    Subtitle = "Her dilimde ayrı bir özen, her lokmada eşsiz bir tat...",
                    BackgroundImageUrl = "/images/hero-bg.jpg",
                    CtaText = "Tatlılarımızı Keşfedin",
                    CtaLink = "/Sweets"
                }
            );

            modelBuilder.Entity<AboutSection>().HasData(
                new AboutSection
                {
                    Id = 1,
                    Title = "Biz Kimiz?",
                    Content = "Pudra Pastası, yılların getirdiği tecrübe ve anneanne tariflerinin modern dokunuşlarla harmanlandığı küçük ama sıcak bir mutfaktır. Katkı maddesi kullanmadan, tamamen doğal ve taze malzemelerle hazırladığımız el yapımı tatlılarımızı sizlere sunmaktan mutluluk duyuyoruz.",
                    ImageUrl = "/images/about.jpg"
                }
            );

            modelBuilder.Entity<NavigationMenuItem>().HasData(
                new NavigationMenuItem { Id = Guid.Parse("10000000-0000-0000-0000-000000000000"), Title = "Ana Sayfa", Url = "/", DisplayOrder = 1, IsActive = true },
                new NavigationMenuItem { Id = Guid.Parse("20000000-0000-0000-0000-000000000000"), Title = "Tatlılarımız", Url = "/Sweets", DisplayOrder = 2, IsActive = true },
                new NavigationMenuItem { Id = Guid.Parse("30000000-0000-0000-0000-000000000000"), Title = "Hakkımızda", Url = "/Home/About", DisplayOrder = 3, IsActive = true },
                new NavigationMenuItem { Id = Guid.Parse("40000000-0000-0000-0000-000000000000"), Title = "İletişim", Url = "/Home/Contact", DisplayOrder = 4, IsActive = true }
            );
        }
    }
}
