using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SweetShowcase.Web.Data;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace SweetShowcase.Web.Controllers;

public class SeoController : Controller
{
    private readonly AppDbContext _context;

    public SeoController(AppDbContext context)
    {
        _context = context;
    }

    [Route("sitemap.xml")]
    public async Task<IActionResult> Sitemap()
    {
        var domain = $"{Request.Scheme}://{Request.Host}";

        XNamespace xmlns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var root = new XElement(xmlns + "urlset");

        // Static pages
        var staticPages = new List<(string url, double priority)>
        {
            ("/", 1.0),
            ("/tatlilar", 0.8),
            ("/hakkimizda", 0.6),
            ("/iletisim", 0.6)
        };

        foreach (var page in staticPages)
        {
            root.Add(new XElement(xmlns + "url",
                new XElement(xmlns + "loc", domain + page.url),
                new XElement(xmlns + "lastmod", DateTime.UtcNow.ToString("yyyy-MM-dd")),
                new XElement(xmlns + "changefreq", "daily"),
                new XElement(xmlns + "priority", page.priority.ToString("F1", System.Globalization.CultureInfo.InvariantCulture))
            ));
        }

        // Dynamic pages (Sweets)
        var sweets = await _context.Sweets
            .Where(s => s.IsActive && !string.IsNullOrEmpty(s.Slug))
            .ToListAsync();

        foreach (var sweet in sweets)
        {
            root.Add(new XElement(xmlns + "url",
                new XElement(xmlns + "loc", $"{domain}/tatli/{sweet.Slug}"),
                new XElement(xmlns + "lastmod", sweet.UpdatedAt.ToString("yyyy-MM-dd")),
                new XElement(xmlns + "changefreq", "weekly"),
                new XElement(xmlns + "priority", "0.9")
            ));
        }

        var xml = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), root);
        var stringWriter = new Utf8StringWriter();
        xml.Save(stringWriter);

        return Content(stringWriter.ToString(), "application/xml", Encoding.UTF8);
    }

    [Route("robots.txt")]
    public IActionResult Robots()
    {
        var domain = $"{Request.Scheme}://{Request.Host}";
        
        var sb = new StringBuilder();
        sb.AppendLine("User-agent: *");
        sb.AppendLine("Allow: /");
        sb.AppendLine("Disallow: /Admin/"); // Do not index admin area
        sb.AppendLine();
        sb.AppendLine($"Sitemap: {domain}/sitemap.xml");

        return Content(sb.ToString(), "text/plain", Encoding.UTF8);
    }
}

// Helper for UTF8 XML without BOM
public class Utf8StringWriter : StringWriter
{
    public override Encoding Encoding => Encoding.UTF8;
}
