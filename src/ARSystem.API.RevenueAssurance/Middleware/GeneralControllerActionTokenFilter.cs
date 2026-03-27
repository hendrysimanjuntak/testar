using ARSystem.API.Recurring.Controllers;
using ARSystem.Integration.SecureAccess.ActionTokenAuth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using SecureAccessServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.API.RevenueAssurance.Middleware
{
    public class GeneralControllerActionTokenFilter : IAsyncAuthorizationFilter
    {
        private readonly UserServiceClient _authSvc;

        public GeneralControllerActionTokenFilter(UserServiceClient authSvc)
        {
            _authSvc = authSvc;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            // 1) Hanya untuk controller yang mewarisi GeneralController<,>
            if (context.ActionDescriptor is not ControllerActionDescriptor cad)
                return;

            var baseType = cad.ControllerTypeInfo.BaseType;
            if (baseType == null
                || !baseType.IsGenericType
                || baseType.GetGenericTypeDefinition() != typeof(GeneralController<,>))
            {
                // bukan GeneralController → skip
                return;
            }

            // 2) Tentukan “key” untuk mencari konstan token
            //    misal: ControllerName + "_" + HttpMethod
            var ctrlName = cad.ControllerName;     // e.g. "idxCompanyGroup"
            var action = cad.ActionName;         // e.g. "Get", "Post", "Put", "GetById"
            var httpVerb = context.HttpContext.Request.Method; // "GET", "POST", ...
            var key = $"{ctrlName}_{action}_{httpVerb}";

            // 3) Refleksi ke ActionTokenHelper untuk get konstanta
            var field = typeof(ActionTokenConst)
                .GetField(key, BindingFlags.Public | BindingFlags.Static);
            if (field == null)
            {
                // Tidak ada token → Anda bisa
                //   - Deny akses, atau
                //   - Lewati (anggap fallbackPolicy saja)
                return;
            }
            var token = field.GetValue(null) as string;
            if (string.IsNullOrEmpty(token))
                return;

            // 4) Ambil user‐token dari klaim
            var userToken = context.HttpContext.User
                .FindFirst("UserToken")?.Value;
            if (string.IsNullOrEmpty(userToken))
            {
                context.Result = new ForbidResult();
                return;
            }

            // 5) Panggil service untuk validasi akses
            var ok = false;
            try
            {
                ok = await _authSvc.CheckUserAccessNewAsync(userToken, token);
            }
            catch
            {
                ok = false;
            }

            if (!ok)
                context.Result = new ForbidResult();
            // else biarkan lanjut ke action.
        }
    }
}
