using ARSystem.Application.DependencyInjection;
using ARSystem.Application.Helpers;
using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Modules.RestHelper;
using ARSystem.Application.Middleware;
using ARSystem.Application.Middlewares;
using ARSystem.Application.Services;
using ARSystem.Application.Services.Entities;
using ARSystem.Application.Services.Modules.RestHelper;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using ARSystem.Infrastructure.Interfaces;
using ARSystem.Infrastructure.Repositories;
using ARSystem.Integration.SecureAccess.ActionToken;
using ARSystem.Integration.SecureAccess.Extensions;
using ARSystem.Integration.SecureAccess.Extensions;
using ARSystem.Integration.SecureAccess.Helpers;
using ARSystem.Integration.SecureAccess.Interfaces;
using ARSystem.Integration.SecureAccess.Models.Account;
using ARSystem.Integration.SecureAccess.Services.User;
using ARSystem.Web.Filters;
using ARSystem.Web.Helper;
using ARSystem.Web.Middleware;
using ARSystem.Web.Models;
using ARSystem.Web.Models.UserCompany;
using ARSystem.Web.Services;
using DinkToPdf;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Math;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.FileProviders;
using SecureAccessService;
using SecureAccessServiceReference;
using StackExchange.Redis;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddResponseCompression(options =>
{
	options.Providers.Add<GzipCompressionProvider>();
	options.Providers.Add<BrotliCompressionProvider>();
});

ConfigHelper.Configure(builder.Configuration);

//Build gRPC
string grpcUrl = builder.Configuration["SecureAccessServiceUrl"];

builder.Services.AddGrpcClient<Authentication.AuthenticationClient>(o =>
{
    o.Address = new Uri(grpcUrl);
});
// Register client proto lainnya jika perlu (AccessClient, AuthorizationClient)
builder.Services.AddGrpcClient<Access.AccessClient>(o =>
{
    o.Address = new Uri(grpcUrl);
});


// 1. Konfigurasi Options Pattern untuk RecaptchaSettings
builder.Services.Configure<RecaptchaSettings>(
    builder.Configuration.GetSection("GoogleReCaptcha"));

// 2. Tambahkan HttpClient untuk RecaptchaService
builder.Services.AddHttpClient<IRecaptchaService, RecaptchaService>();

// 3. Daftarkan RecaptchaService sebagai Scoped atau Transient
builder.Services.AddScoped<IRecaptchaService, RecaptchaService>(); // Scoped biasanya cukup 
builder.Services.AddScoped<PortalDataFilter>();
builder.Services.AddScoped<ILayoutRescueService, LayoutRescueService>();

// Add services to the container.
builder.Services.AddTransient<IRestHelperService, RestHelperService>();
builder.Services.AddSingleton<ICoreDbContextFactory, CoreDbContextFactory>();
builder.Services.AddScoped<IUnitOfWorkFactory, UnitOfWorkFactory>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
var appAssembly = Assembly.Load("ARSystem.Application");
builder.Services.AddServicesByConvention(appAssembly, "ARSystem.Application.Services");
builder.Services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));

if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    var context = new CustomAssemblyLoadContext();
    var dllPath = Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox", "windows", "libwkhtmltox.dll");
    context.LoadUnmanagedLibrary(dllPath);
}
else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
{
    var context = new CustomAssemblyLoadContext();
    var soPath = Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox", "linux", "libwkhtmltox.so");
    context.LoadUnmanagedLibrary(soPath);
}

builder.Services.Configure<FormOptions>(options =>
{
    options.ValueCountLimit = int.MaxValue;
});


builder.Services.AddScoped<PdfHelper>();
//builder.Services.AddScoped<IPdfService, PdfService>(); 


// Daftarkan converter (jalan di semua OS)
builder.Services.AddSingleton<IConverter>(new SynchronizedConverter(new PdfTools()));

// 1. KONFIGURASI Cookie Authentication sebagai skema default

//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//	.AddCookie(options =>
//	{
//		ConfigureCookie(options, builder.Environment);
//	});

var authMode = builder.Configuration["Auth:Mode"];
bool isJwtMode = string.Equals(authMode, "JWT", StringComparison.OrdinalIgnoreCase);

if (isJwtMode)
{
    // MODE: JWT (Integration/Production)
    // Menggunakan Extension class untuk setup JWT Bearer
    builder.Services.AddJwtAuthConfig(builder.Configuration);
}
else
{
    // MODE: LoginPage (Traditional/Development)
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            ConfigureCookie(options, builder.Environment);
        });
}

//// Shared key hanya saat Development
//var keyPath = builder.Configuration["DataProtection:KeyPath"];

//if (builder.Environment.IsDevelopment() && !string.IsNullOrEmpty(keyPath))
//{
//	builder.Services.AddDataProtection()
//		.PersistKeysToFileSystem(new DirectoryInfo(keyPath))
//		.SetApplicationName("ARSystem");
//}

//Redis Shared Key Cookie
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
	ConnectionMultiplexer.Connect(builder.Configuration["Redis:Configuration"])
);

var redis = builder.Services.BuildServiceProvider().GetRequiredService<IConnectionMultiplexer>();

builder.Services.AddSingleton<IRedisCacheService, RedisCacheService>();

builder.Services.AddDataProtection()
	.SetApplicationName(builder.Configuration["ApplicationInfo:ApplicationID"]) 
	.PersistKeysToStackExchangeRedis(redis, "DataProtection-Keys");


// 2. KONFIGURASI Global Authorization Policy (sama seperti sebelumnya)
builder.Services.AddAuthorization(options =>
{
	options.DefaultPolicy = new AuthorizationPolicyBuilder()
		.RequireAuthenticatedUser()
		.Build();
});

var secureAccessEndpoint = builder.Configuration.GetSection("SecureAccess")["Endpoint"]!;

//Secure Access
builder.Services.AddSecureAccessClients(builder.Configuration);

//builder.Services.AddSingleton<System.ServiceModel.ChannelFactory<IUserService>>(provider =>
//{
//    var binding = new System.ServiceModel.BasicHttpBinding();
//    var endpoint = new System.ServiceModel.EndpointAddress(secureAccessEndpoint);
//    return new System.ServiceModel.ChannelFactory<IUserService>(binding, endpoint);
//});

//builder.Services.AddScoped<IUserService>(provider =>
//    provider.GetRequiredService<System.ServiceModel.ChannelFactory<IUserService>>().CreateChannel());

//// Lakukan hal serupa untuk IYourMfaServiceClient
///**/
//builder.Services.AddSingleton<System.ServiceModel.ChannelFactory<IMFAService>>(provider => {
//    // Konfigurasi binding dan endpoint address di sini atau dari appsettings.json
//    var binding = new System.ServiceModel.BasicHttpBinding(); // Atau binding lain
//    var endpoint = new System.ServiceModel.EndpointAddress(secureAccessEndpoint); // Ganti URL
//    return new System.ServiceModel.ChannelFactory<IMFAService>(binding, endpoint);
//});

//builder.Services.AddScoped<IMFAService>(provider =>
//    provider.GetRequiredService<System.ServiceModel.ChannelFactory<IMFAService>>().CreateChannel());

//builder.Services.AddSingleton<System.ServiceModel.ChannelFactory<IAccessService>>(provider => {
//    // Konfigurasi binding dan endpoint address di sini atau dari appsettings.json
//    //var binding = new System.ServiceModel.BasicHttpBinding(); // Atau binding lain
//    //var endpoint = new System.ServiceModel.EndpointAddress(Common.GetConfiguration().GetSection("SecureAccess")["Endpoint"]); // Ganti URL
//    var endpoint = new System.ServiceModel.EndpointAddress(secureAccessEndpoint);

//    var binding = new System.ServiceModel.BasicHttpBinding
//    {
//        MaxReceivedMessageSize = 10485760,
//        MaxBufferSize = 10485760,
//        MaxBufferPoolSize = 10485760,
//        ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas
//        {
//            MaxDepth = 64,
//            MaxStringContentLength = 10485760,
//            MaxArrayLength = 10485760,
//            MaxBytesPerRead = 4096,
//            MaxNameTableCharCount = 16384
//        }
//    };
//    return new System.ServiceModel.ChannelFactory<IAccessService>(binding, endpoint);
//});

//builder.Services.AddScoped<IAccessService>(provider =>
//    provider.GetRequiredService<System.ServiceModel.ChannelFactory<IAccessService>>().CreateChannel());

//// --- Pastikan Anda mendaftarkan WCF Client dengan benar ---

//User Profile 
builder.Services.Configure<UserProfileApiSettings>(
	builder.Configuration.GetSection("UserProfileApi"));
builder.Services.Configure<ApplicationInfoSettings>(
	builder.Configuration.GetSection("ApplicationInfo"));
builder.Services.Configure<ApiModulesSettings>(builder.Configuration.GetSection("ApiModules"));
builder.Services.Configure<ApiModulesSettings>(options =>
{
    options.BaseUrl = builder.Configuration["BaseUrl"];
});

builder.Services.AddHttpClient<IUserProfileService, UserProfileService>();

// 4. DAFTARKAN AuthService
//builder.Services.AddScoped<IAccountService, AccountService>();

// 5. DAFTARKAN Service reCAPTCHA (sama seperti sebelumnya)
//builder.Services.Configure<RecaptchaSettings>(builder.Configuration.GetSection("GoogleReCaptchaV3"));
//builder.Services.AddHttpClient<IRecaptchaService, RecaptchaService>();
//builder.Services.AddScoped<IRecaptchaService, RecaptchaService>();

// 6. KONFIGURASI TempData Provider (jika menggunakan TempData untuk state MFA)
//builder.Services.AddDistributedMemoryCache(); // Atau provider cache lain
//builder.Services.AddSession(options =>
//{
//	options.IdleTimeout = TimeSpan.FromMinutes(30); // Timeout pendek untuk data sesi TempData MFA
//	options.Cookie.HttpOnly = true;
//	options.Cookie.IsEssential = true; // Tandai sebagai esensial agar berfungsi
//});

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IUrlBuilder, UrlBuilder>();

builder.Services.AddStackExchangeRedisCache(options =>
{
	options.Configuration = builder.Configuration["Redis:Configuration"];
	options.InstanceName = (builder.Configuration["ApplicationInfo:ApplicationName"] + "AppSession");
});

builder.Services.AddSession(options =>
{
    options.Cookie.Name = (builder.Configuration["ApplicationInfo:ApplicationName"] + "AppSession");
    options.IdleTimeout = TimeSpan.FromHours(1);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
});




//// ---- Konfigurasi WCF Client ----
//builder.Services.AddScoped<SecureAccessServiceReference.IUserService>(provider =>
//{
//	// Tentukan Binding: Ini *sangat* bergantung pada konfigurasi WCF Service Anda.
//	// BasicHttpBinding adalah yang paling umum dan kompatibel.
//	// Jika service Anda menggunakan binding lain (wsHttpBinding, netTcpBinding),
//	// Anda perlu menggunakan binding yang sesuai di sini.
//	var binding = new BasicHttpBinding();

//	// Jika service Anda menggunakan HTTPS, uncomment dan sesuaikan:
//	// if (builder.Environment.IsProduction()) // Contoh: hanya pakai https di production
//	// {
//	//     binding.Security.Mode = BasicHttpSecurityMode.Transport;
//	// }

//	// Tentukan Endpoint Address (tanpa ?wsdl)
//	var endpointAddress = new EndpointAddress("http://10.8.0.167:8801/SecureAccessService.svc");

//	// Buat instance client
//	// Nama 'UserServiceClient' mungkin berbeda tergantung WSDL Anda, periksa kode yang dihasilkan
//	var client = new SecureAccessServiceReference.UserServiceClient(binding, endpointAddress);

//	// Opsi konfigurasi tambahan jika diperlukan (misalnya, timeouts, ukuran message)
//	// client.Endpoint.Binding.SendTimeout = TimeSpan.FromMinutes(5);
//	// client.Endpoint.Binding.ReceiveTimeout = TimeSpan.FromMinutes(5);

//	return client;
//});
//// ---- Akhir Konfigurasi WCF Client ----

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<PortalDataFilter>();
    options.Conventions.Add(new SubAreaRouteConvention());
    options.Filters.Add<ActionTokenFilter>();

    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter(policy));
}).AddRazorRuntimeCompilation();


builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "ARSystem-XSRF-TOKEN";

    if (builder.Environment.IsProduction() || builder.Environment.EnvironmentName == "UAT")
    {
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Wajib HTTPS
        options.Cookie.SameSite = SameSiteMode.None; // Wajib jika cross-site/iframe
    }
    else
    {
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
    }

    options.Cookie.HttpOnly = true;
});


var app = builder.Build();

app.UseForwardedHeaders();

app.Use(async (context, next) =>
{
    // Jika request datang dari UAT/Prod, kita paksa anggap HTTPS
    if (app.Environment.IsProduction() || app.Environment.EnvironmentName == "UAT")
    {
        context.Request.Scheme = "https";
    }
    await next();
});

app.UseResponseCompression();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

var fileUploadPaths = builder.Configuration.GetSection("FileUploadSettings:Path").Get<List<PathConfig>>();

if (!Directory.Exists(fileUploadPaths[0].Path))
{
    Directory.CreateDirectory(fileUploadPaths[0].Path);
}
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
app.UseMiddleware<CaseInsensitiveStaticFilesMiddleware>();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

if (isJwtMode)
{
    app.UseMiddleware<JwtAnonymousRedirectMiddleware>();
}

app.UseAuthentication();

if (isJwtMode)
{
    // CONTEXT HYDRATION: Isi Redis/UserMenu jika kosong
    app.UseMiddleware<SharedAuthMiddleware>();
}
else
{
    // Legacy middleware jika diperlukan di mode traditional
    app.UseMiddleware<TokenValidationMiddleware>();
}


app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.MapControllerRoute(
//    name: "areas",
//    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();


void ConfigureCookie(CookieAuthenticationOptions options, IWebHostEnvironment env)
{
	options.Cookie.Name = "ARSystem.AuthCookie";
	options.LoginPath = "/Account/Login";
	options.LogoutPath = "/Account/Logout";
	options.AccessDeniedPath = "/Account/AccessDenied";
	options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
	options.SlidingExpiration = true;
    options.Cookie.MaxAge = TimeSpan.FromDays(7);

    if (env.IsProduction())
	{
		// Konfigurasi untuk cross-subdomain + secure di production
		options.Cookie.Domain = ".tower-bersama.com";
		options.Cookie.SameSite = SameSiteMode.None;
		options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
	}
	else
	{
		// Untuk development lokal tanpa HTTPS
		options.Cookie.SameSite = SameSiteMode.Lax;
		options.Cookie.SecurePolicy = CookieSecurePolicy.None;
	}
}