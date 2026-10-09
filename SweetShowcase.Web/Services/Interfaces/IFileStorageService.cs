namespace SweetShowcase.Web.Services.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string subDirectory = "");
        void DeleteFile(string fileUrl);
    }
}
