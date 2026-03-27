using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System;

namespace ARSystem.Web.Middleware
{
    public class CaseInsensitiveStaticFilesMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IFileProvider _fileProvider;

        public CaseInsensitiveStaticFilesMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            _fileProvider = env.WebRootFileProvider;
        }

        public async Task Invoke(HttpContext context)
        {
            var path = context.Request.Path.Value;

            if (!string.IsNullOrEmpty(path) &&
                Path.HasExtension(path) &&
                !path.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var correctedPath = await GetActualFilePathIgnoreCaseAsync(path);
                    if (correctedPath != null)
                    {
                        context.Request.Path = new PathString(correctedPath);
                    }
                }
                catch
                {
                }
            }

            await _next(context);
        }

        private async Task<string?> GetActualFilePathIgnoreCaseAsync(string requestPath)
        {
            var segments = requestPath.Trim('/').Split('/');

            IDirectoryContents directory = _fileProvider.GetDirectoryContents("");

            var resolvedSegments = new List<string>();

            foreach (var segment in segments)
            {
                if (!directory.Exists) return null;

                var match = directory.FirstOrDefault(f =>
                    f.Name.Equals(segment, StringComparison.OrdinalIgnoreCase));

                if (match == null)
                    return null;

                resolvedSegments.Add(match.Name);

                if (match.IsDirectory)
                {
                    directory = _fileProvider.GetDirectoryContents(string.Join('/', resolvedSegments));
                }
            }

            return "/" + string.Join('/', resolvedSegments);
        }
    }
}