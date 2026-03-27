using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.ActionToken
{
    public class ActionTokenPolicyProvider : IAuthorizationPolicyProvider
    {
        const string POLICY_PREFIX = "ActionToken";
        private readonly DefaultAuthorizationPolicyProvider _fallback;

        public ActionTokenPolicyProvider(IOptions<AuthorizationOptions> options)
        {
            _fallback = new DefaultAuthorizationPolicyProvider(options);
        }

        public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
            => _fallback.GetDefaultPolicyAsync();

        public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
            => _fallback.GetFallbackPolicyAsync();

        public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            if (policyName.StartsWith($"{POLICY_PREFIX}:"))
            {
                var token = policyName.Substring(POLICY_PREFIX.Length + 1);
                var policy = new AuthorizationPolicyBuilder()
                    .AddRequirements(new ActionTokenRequirement(token))
                    .Build();
                return Task.FromResult<AuthorizationPolicy?>(policy);
            }

            // fallback ke policy biasa (misal [Authorize(Roles=...)] dsb.
            return _fallback.GetPolicyAsync(policyName);
        }
    }
}
