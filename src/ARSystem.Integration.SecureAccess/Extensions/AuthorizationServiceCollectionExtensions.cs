using ARSystem.Integration.SecureAccess.ActionToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.Extensions
{
    public static class AuthorizationServiceCollectionExtensions
    {
        public static IServiceCollection AddSharedActionTokenAuth(this IServiceCollection services)
        {
            
            //policy provider + handler
            services.AddSingleton<IAuthorizationPolicyProvider, ActionTokenPolicyProvider>();
            services.AddScoped<IAuthorizationHandler, ActionTokenHandler>();
            services.AddScoped<ActionTokenFilter>();

            return services;
        }
    }
}
