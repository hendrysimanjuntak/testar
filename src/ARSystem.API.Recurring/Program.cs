using ARSystem.API.Recurring.Middleware;
using ARSystem.Application.DependencyInjection;
using ARSystem.Infrastructure.Data;
using ARSystem.Infrastructure.Interfaces;
using ARSystem.Infrastructure.Repositories;
using ARSystem.Infrastructure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.Claims;
using StackExchange.Redis;
using DocumentFormat.OpenXml.Vml.Office;
using SecureAccessServiceReference;
using ARSystem.Application.Security;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Services.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<CoreDbContext>((serviceProvider, options) =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var encryptedConnectionString = configuration.GetConnectionString("TBIGSYSDB01_TBGARSystem");
    string decryptedConnectionString = CryptoHelper.Decrypt(encryptedConnectionString); // Gunakan CryptoHelper Anda

    options.UseSqlServer(decryptedConnectionString);
    options.UseLazyLoadingProxies();
});

builder.Services.AddSingleton<ICoreDbContextFactory, CoreDbContextFactory>();
builder.Services.AddScoped<IUnitOfWorkFactory, UnitOfWorkFactory>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));


//WCF
var secureAccessEndpoint = builder.Configuration.GetSection("SecureAccess")["Endpoint"]!;

builder.Services.AddSingleton<System.ServiceModel.ChannelFactory<IUserService>>(provider =>
{
    var binding = new System.ServiceModel.BasicHttpBinding();
    var endpoint = new System.ServiceModel.EndpointAddress(secureAccessEndpoint);
    return new System.ServiceModel.ChannelFactory<IUserService>(binding, endpoint);
});
builder.Services.AddScoped<IUserService>(provider =>
    provider.GetRequiredService<System.ServiceModel.ChannelFactory<IUserService>>().CreateChannel());


var appAssembly = Assembly.Load("ARSystem.Application");
builder.Services.AddServicesByConvention(appAssembly, "ARSystem.Application.Services");
builder.Services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));


var env = builder.Environment;

// === 1. Tambahkan CORS untuk Production ===
if (env.IsProduction())
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowProductionWebApp", policy =>
        {
            policy.WithOrigins("https://arsystem.tower-bersama.com") // Ganti sesuai domain frontend
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
    });
}
else
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.SetIsOriginAllowed(origin =>
            {
                //Unsecure Localhost
                if (origin.StartsWith("http://localhost"))
                    return true;

                //Secure Localhost
                if (origin.StartsWith("https://localhost"))
                    return true;

                // IP SIT
                if (origin.StartsWith("http://192.168.1."))
                    return true;

                // Domain SIT
                if (origin.StartsWith("http://tbgappdev111", StringComparison.OrdinalIgnoreCase))
                    return true;

                // Unsecure URL SIT
                if (origin.StartsWith("http://tbgdevapp.tower-bersama.com", StringComparison.OrdinalIgnoreCase))
                    return true;

                // Secure URL SIT
                if (origin.StartsWith("https://tbgdevapp.tower-bersama.com", StringComparison.OrdinalIgnoreCase))
                    return true;

                // Kalau tidak sesuai, tolak
                return false;
            })
            .AllowCredentials()
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
    });
}

//Redis Shared Key Cookie
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(builder.Configuration["Redis:Configuration"])
);

var redis = builder.Services.BuildServiceProvider().GetRequiredService<IConnectionMultiplexer>();

builder.Services.AddDataProtection()
    .SetApplicationName(builder.Configuration["ApplicationInfo:ApplicationID"])
    .PersistKeysToStackExchangeRedis(redis, "DataProtection-Keys");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        ConfigureCookie(options, env); // Panggil method ConfigureCookie Anda yang sudah ada

        // PENTING: Tambahkan Events ini untuk validasi real-time
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async context =>
            {
                var wcfUserService = context.HttpContext.RequestServices.GetRequiredService<SecureAccessServiceReference.IUserService>();

                var userToken = context.Principal?.FindFirst(CustomClaimTypes.UserToken)?.Value;

                if (string.IsNullOrEmpty(userToken))
                {
                    context.RejectPrincipal();
                    return;
                }

                try
                {
                    var wcfResponse = await wcfUserService.CheckUserTokenAsync(userToken);

                    if (wcfResponse == null)
                    {
                        context.RejectPrincipal();
                    }
                }
                catch (Exception ex)
                {
                    context.RejectPrincipal();
                }
            },
            OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }
        };
    });

// === 3. Tambahkan Authorization Fallback Policy ===
if (!env.IsDevelopment())
{
    builder.Services.AddAuthorization(options =>
    {
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
    });
}

// === 5. Tambahkan Controller dan Swagger ===
builder.Services.AddControllers(options =>
{
    options.Filters.Add<StandardResponseFilter>();
    options.Conventions.Add(new SubAreaRouteConvention());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// === 6. Middleware Pipeline ===

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

if (app.Environment.IsProduction())
{
    app.UseCors("AllowProductionWebApp");
}
else
{
    app.UseCors("AllowAll");
}


app.UseHttpsRedirection();
app.UseMiddleware<ApiExceptionMiddleware>();


app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();


void ConfigureCookie(CookieAuthenticationOptions options, IWebHostEnvironment env)
{
    options.Cookie.Name = "ARSystem.AuthCookie";

    if (env.IsProduction())
    {
        options.Cookie.Domain = ".tower-bersama.com";
        options.Cookie.SameSite = SameSiteMode.None;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    }
    else
    {
        // Untuk localhost atau pengujian lokal
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.None;
    }

    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

    options.Events = new CookieAuthenticationEvents
    {
        OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        },
        OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }
    };
}
