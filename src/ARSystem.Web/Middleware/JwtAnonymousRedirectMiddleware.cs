// File: ARSystem.Web/Middleware/JwtAnonymousRedirectMiddleware.cs

namespace ARSystem.Web.Middleware;

public class JwtAnonymousRedirectMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _portalLoginUrl;
    private readonly bool _isJwtMode;

    // Path yang boleh diakses di JWT mode (selain yang sudah terproteksi)
    private static readonly HashSet<string> _allowedPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/Account/Logout"
    };

    // Path yang harus di-redirect ke Portal Login ketika JWT mode
    private static readonly HashSet<string> _redirectPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/Account/Login",
        "/Account/LoginMfa"
    };

    public JwtAnonymousRedirectMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        var authMode = configuration["Auth:Mode"];
        _isJwtMode = string.Equals(authMode, "JWT", StringComparison.OrdinalIgnoreCase);
        _portalLoginUrl = configuration["Auth:LoginRedirect"] ?? "/";
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (_isJwtMode)
        {
            var path = context.Request.Path.Value ?? string.Empty;

            bool isRedirectPath = _redirectPaths.Any(p =>
                path.StartsWith(p, StringComparison.OrdinalIgnoreCase));

            if (isRedirectPath && context.Request.Method == HttpMethods.Get)
            {
                context.Response.Redirect(_portalLoginUrl);
                return;
            }
        }

        await _next(context);
    }
}