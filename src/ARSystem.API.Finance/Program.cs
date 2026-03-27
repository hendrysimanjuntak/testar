using ARSystem.API.Finance.Hubs;
using ARSystem.API.Finance.Middleware;
using ARSystem.API.Finance.Workers.Queues;
using ARSystem.Application.DependencyInjection;
using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Application.Middleware;
using ARSystem.Application.Middlewares;
using ARSystem.Application.Security;
using ARSystem.Application.Services;
using ARSystem.Application.Services.Entities;
using ARSystem.Application.Services.Modules.RestHelper;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure;
using ARSystem.Infrastructure.Data;
using ARSystem.Infrastructure.Interfaces;
using ARSystem.Infrastructure.Repositories;
using ARSystem.Integration.SecureAccess.ActionToken;
using ARSystem.Integration.SecureAccess.Extensions;
using ARSystem.Integration.SecureAccess.Helpers;
using ARSystem.Integration.SecureAccess.Services.User;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using SecureAccessService;
using SecureAccessServiceReference;
using StackExchange.Redis;
using System.Reflection;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder
    .Services.AddResponseCompression(options =>
{
	options.Providers.Add<GzipCompressionProvider>();
	options.Providers.Add<BrotliCompressionProvider>();
});

ConfigHelper.Configure(builder.Configuration);

string grpcUrl = builder.Configuration["SecureAccessServiceUrl"];
builder.Services.AddGrpcClient<Authentication.AuthenticationClient>(o => {
    o.Address = new Uri(grpcUrl);
});
builder.Services.AddGrpcClient<Access.AccessClient>(o => {
    o.Address = new Uri(grpcUrl);
});

builder.Services.AddHttpClient<IUserProfileService, UserProfileService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IUrlBuilder, UrlBuilder>();

builder.Services.AddScoped<IRestHelperService, RestHelperService>();
builder.Services.AddSingleton<IRedisCacheService, RedisCacheService>();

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

builder.Services.Configure<FormOptions>(options =>
{
    options.ValueCountLimit = int.MaxValue;
});

builder.Services.AddSecureAccessClients(builder.Configuration);


var appAssembly = Assembly.Load("ARSystem.Application");
builder.Services.AddServicesByConvention(appAssembly, "ARSystem.Application.Services");
builder.Services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));


var env = builder.Environment;


builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(builder.Configuration["Redis:Configuration"])
);

var redis = builder.Services.BuildServiceProvider().GetRequiredService<IConnectionMultiplexer>();

builder.Services.AddDataProtection()
    .SetApplicationName(builder.Configuration["ApplicationInfo:ApplicationID"])
    .PersistKeysToStackExchangeRedis(redis, "DataProtection-Keys");

var authMode = builder.Configuration["Auth:Mode"];
bool isJwtMode = string.Equals(authMode, "JWT", StringComparison.OrdinalIgnoreCase);

if (isJwtMode)
{
    builder.Services.AddJwtAuthConfig(builder.Configuration);
}
else
{
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        ConfigureCookie(options, env);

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
}

    builder.Services.AddAuthorization(options =>
    {
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
    });


builder.Services.AddControllers(options =>
{
    options.Filters.Add<ActionTokenFilter>(); options.Filters.Add<ActionTokenFilter>();
    options.Filters.Add<StandardResponseFilter>();
    options.Conventions.Add(new SubAreaRouteConvention());
});

builder.Services.AddSignalR();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IBulkyJobQueue, BulkyJobQueue>();
builder.Services.AddHostedService<BulkyWorker>();

var app = builder.Build();

app.UseResponseCompression();


if (!app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


var fileUploadPaths = builder.Configuration.GetSection("FileUploadSettings:Path").Get<List<PathConfig>>();
FileHelper.Initialize(fileUploadPaths[0].Path);
foreach (var item in fileUploadPaths)
{
    if (!Directory.Exists(item.Path))
    {
        Directory.CreateDirectory(item.Path);
    }

    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(item.Path),
        RequestPath = item.Name
    });
}


app.UseHttpsRedirection();
app.UseMiddleware<ApiExceptionMiddleware>();

if (isJwtMode)
{
    app.UseMiddleware<JwtRefreshMiddleware>();
}
app.UseAuthentication();

if (isJwtMode)
{
    app.UseMiddleware<SharedAuthMiddleware>();
}


app.UseAuthorization();
app.MapHub<ProgressHub>("/progressHub");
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
        options.Cookie.SameSite = SameSiteMode.None;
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
