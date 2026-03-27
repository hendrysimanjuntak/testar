using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.Helpers
{
    public static class ConfigHelper
    {
        private static IConfiguration _configuration;

        public static void Configure(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public static string GetAccessTokenCookieName()
        {
            return _configuration["Auth:Jwt:CookieName"]!;
        }

        public static string GetRefreshTokenCookieName()
        {
            return _configuration["Auth:Jwt:RefreshTokenCookieName"]!;
        }

        public static string GetAccessTokenCookieDomain()
        {
            return _configuration["Auth:Jwt:Domain"]!;
        }

        public static string GetRefreshTokenCookieDomain()
        {
            return _configuration["Auth:Jwt:Domain"]!;
        }
        public static int GetAccessTokenCookieLifetimeInMinutes()
        {
            return int.Parse(_configuration["Auth:Jwt:AccessLifetimeInMinutes"]!);
        }

        public static int GetRefreshTokenCookieLifetimeInMinutes()
        {
            return int.Parse(_configuration["Auth:Jwt:RefreshLifetimeInMinutes"]!);
        }

        //public static bool IsProduction()
        //{
        //    return _configuration[HostDefaults.EnvironmentKey]
        //   ?.Equals(Environments.Production, StringComparison.OrdinalIgnoreCase) == true;
        //}

        public static bool IsProduction()
        {
            var envName = _configuration[HostDefaults.EnvironmentKey];

            // Return TRUE jika Production ATAU (||) UAT
            return string.Equals(envName, Environments.Production, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(envName, "UAT", StringComparison.OrdinalIgnoreCase);
        }
    }

}
