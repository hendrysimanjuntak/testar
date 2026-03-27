using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Helpers
{
    public static class FileHelper
    {
        private static string? basePath;

        public static void Initialize(string basePathConfig)
        {
            if (string.IsNullOrEmpty(basePathConfig))
                throw new ArgumentException("FileUploadSettings:BasePath is not configured.");

            basePath = basePathConfig;
        }

        public static string GetBasePath()
        {
            if (string.IsNullOrEmpty(basePath))
                throw new InvalidOperationException("FileHelper is not initialized. Call Initialize() first.");

            return basePath!;
        }

        public static async Task SaveFileAsync(IFormFile file, string fullPath)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is null or empty");

            var folder = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);
        }

        public static async Task DeleteFileAsync(string filePath)
        {
            string fullPath = Path.Combine(basePath, filePath.Replace("/", Path.DirectorySeparatorChar.ToString()));
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        public static string GenerateFilePath(string folderPath, string originalFileName)
        {
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string safeFileName = Path.GetFileName(originalFileName);
            string newFileName = $"{timestamp}_{safeFileName}";

            return Path.Combine(folderPath, newFileName);
        }
    }

}
