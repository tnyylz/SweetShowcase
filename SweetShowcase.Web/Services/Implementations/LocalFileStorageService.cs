using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SweetShowcase.Web.Services.Interfaces;

namespace SweetShowcase.Web.Services.Implementations
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;

        public LocalFileStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string subDirectory = "")
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null");

            // Eğer wwwroot sunucuda henüz hiç oluşmadıysa WebRootPath null gelebilir, bunu engellemek için:
            var rootPath = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            var uploadsFolder = Path.Combine(rootPath, "uploads", subDirectory);
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + ".webp"; // We save all as webp
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using var image = await Image.LoadAsync(file.OpenReadStream());
            
            // Resize if it's too large (e.g. max width 1920)
            if (image.Width > 1920)
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Mode = ResizeMode.Max,
                    Size = new Size(1920, 1920)
                }));
            }

            await image.SaveAsWebpAsync(filePath);

            var fileUrl = $"/uploads/{subDirectory}/{uniqueFileName}".Replace("//", "/");
            return fileUrl;
        }

        public void DeleteFile(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl)) return;

            var path = fileUrl.TrimStart('/');
            var absolutePath = Path.Combine(_env.WebRootPath, path.Replace("/", "\\"));

            if (File.Exists(absolutePath))
            {
                File.Delete(absolutePath);
            }
        }
    }
}
