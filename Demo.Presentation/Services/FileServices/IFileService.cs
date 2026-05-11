using Microsoft.AspNetCore.Http;

namespace Demo.Presentation.Services.FileServices
{
    public interface IFileService
    {
        Task<string> SaveImageAsync(IFormFile file, CancellationToken cancellationToken = default);

        void DeleteFile(string? filePath);
    }
}
