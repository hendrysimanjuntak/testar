using ARSystem.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services
{
    public class UrlBuilder : IUrlBuilder
    {
        private readonly string _baseUrl;

        public UrlBuilder(IConfiguration config)
        {
            _baseUrl = config["BaseUrl"]?.TrimEnd('/') ?? throw new ArgumentNullException("BaseUrl not set");
        }

        public string BuildAbsoluteUrl(string relativePath)
        {
            return $"{_baseUrl}/{relativePath.TrimStart('/')}".Replace("/", "\\");
        }
    }
}
