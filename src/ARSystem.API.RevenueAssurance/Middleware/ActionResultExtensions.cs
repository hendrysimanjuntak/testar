using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.RevenueAssurance.Middleware
{
    public static class ActionResultExtensions
    {
        public static IActionResult WithMessage(this IActionResult result, HttpContext httpContext, string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                httpContext.Items["CustomMessage"] = message;
            }

            return result;
        }
    }

}
