using Microsoft.AspNetCore.Authorization;
using SecureAccessServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.ActionToken
{
    public class ActionTokenHandler : AuthorizationHandler<ActionTokenRequirement>
    {
        private readonly UserServiceClient _svc;

        public ActionTokenHandler(UserServiceClient svc)
        {
            _svc = svc;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            ActionTokenRequirement requirement)
        {
            // Ambil user token dari klaim (sesuai implementasi Anda)
            var userToken = context.User.FindFirst("UserToken")?.Value;
            if (string.IsNullOrEmpty(userToken))
            {
                context.Fail();
                return;
            }

            bool ok;
            try
            {
                ok = await _svc.CheckUserAccessNewAsync(userToken, requirement.Token);
            }
            catch
            {
                ok = false;
            }

            if (ok)
                context.Succeed(requirement);
            else
                context.Fail();
        }
    }
}
