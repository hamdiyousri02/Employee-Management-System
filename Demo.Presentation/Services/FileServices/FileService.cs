using Microsoft.AspNetCore.Http;

namespace Demo.Presentation.Services.FileServices
{
    public class FileService(IWebHostEnvironment environment) : IFileService
    {
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg",
            ".png",
            ".webp"
        };

        private const long MaxFileSizeInBytes = 2 * 1024 * 1024;

        public async Task<string> SaveImageAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            ValidateImage(file);

            var uploadsDirectory = EnsureUploadsDirectory();
            var extension = Path.GetExtension(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var physicalPath = Path.Combine(uploadsDirectory, uniqueFileName);

            await using var fileStream = new FileStream(physicalPath, FileMode.CreateNew);
            await file.CopyToAsync(fileStream, cancellationToken);

            return $"/uploads/{uniqueFileName}";
        }

        public void DeleteFile(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return;
            }

            var normalizedPath = filePath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
            var webRootPath = EnsureWebRootPath();
            var webRootFullPath = Path.GetFullPath(webRootPath);
            var fullPath = Path.GetFullPath(Path.Combine(webRootFullPath, normalizedPath));

            if (!fullPath.StartsWith(webRootFullPath, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        private static void ValidateImage(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(extension))
            {
                throw new ArgumentException("Only .jpg, .png, and .webp files are allowed.");
            }

            if (file.Length == 0)
            {
                throw new ArgumentException("The uploaded file is empty.");
            }

            if (file.Length > MaxFileSizeInBytes)
            {
                throw new ArgumentException("File size must be less than or equal to 2 MB.");
            }
        }

        private string EnsureUploadsDirectory()
        {
            var webRootPath = EnsureWebRootPath();
            var uploadsPath = Path.Combine(webRootPath, "uploads");
            Directory.CreateDirectory(uploadsPath);
            return uploadsPath;
        }

        private string EnsureWebRootPath()
        {
            var webRootPath = environment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                Directory.CreateDirectory(webRootPath);
            }

            return webRootPath;
        }
    }
}
