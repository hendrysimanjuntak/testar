using ARSystem.Integration.SecureAccess.Interfaces;
using ARSystem.Integration.SecureAccess.Models.Account;
using ARSystem.Integration.SecureAccess.Services.User;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SecureAccessServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.ActionToken
{
    public class ActionTokenFilter : IAsyncAuthorizationFilter
    {
        private readonly IUserService _authSvc;

        public ActionTokenFilter(IUserService authSvc)
        {
            _authSvc = authSvc;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (context.ActionDescriptor is not ControllerActionDescriptor cad)
                return;

            // 1) Reflex: cari nested ActionTokens
            var nested = cad.ControllerTypeInfo
                            .GetNestedType("ActionTokens",
                                BindingFlags.Public | BindingFlags.Static);
            if (nested == null) return;

            // 2) Cari konstanta sesuai nama action (Get, Post, dsb)
            var field = nested.GetField(cad.ActionName,
                            BindingFlags.Public | BindingFlags.Static);
            if (field == null) return;

            var token = field.GetValue(null) as string;
            if (string.IsNullOrEmpty(token))
                return;

            var userToken = context.HttpContext.User.FindFirst("urn:userprofile:usertoken")?.Value;
            if (string.IsNullOrEmpty(userToken))
            {
                if (context.HttpContext.Items.TryGetValue("Shared_Latest_Token", out var itemToken))
                {
                    userToken = itemToken.ToString();
                }
            }

            if (string.IsNullOrEmpty(userToken))
            {
                await HandleUnauthorized(context, cad); // Tambahkan await
                return;
            }

            // 4) Validasi token eksternal
            bool ok;
            try { ok = await _authSvc.CheckUserAccessNewAsync(userToken, token); }
            catch { ok = false; }

            if (!ok)
                await HandleUnauthorized(context, cad);
            // else → lanjut
        }

        private async Task HandleUnauthorized(AuthorizationFilterContext ctx, ControllerActionDescriptor cad)
        {
            // API: cek jika [ApiController] ada di Controller
            bool isApi = cad.ControllerTypeInfo
                             .GetCustomAttribute<ApiControllerAttribute>() != null;

            if (isApi)
            {
                // 401 → StandardResponseFilter yg bungkus ApiResponse.Fail
                ctx.Result = new UnauthorizedResult();
            }
            else
            {
                var layoutService = ctx.HttpContext.RequestServices.GetService<ILayoutRescueService>();

                var viewData = new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary(
                            new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(),
                            new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary())
                {
                    { "Title", "Unauthorized" }
                };

                if (layoutService != null)
                {
                    // Filter minta tolong: "Tolong ambilkan data layout dong buat user ini"
                    var layoutData = await layoutService.GetLayoutDataAsync(ctx.HttpContext.User);

                    if (layoutData != null)
                    {
                        // Masukkan hasil dictionary ke ViewData
                        foreach (var kvp in layoutData)
                        {
                            viewData[kvp.Key] = kvp.Value;
                        }
                    }
                }

                ctx.Result = new ViewResult
                {
                    ViewName = "_Unauthorized",
                    ViewData = viewData
                };
            }
        }
    }
}
