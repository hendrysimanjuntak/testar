using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.ServiceModel;
using SecureAccessServiceReference;
using ARSystem.Integration.SecureAccess.Services.User;
using ARSystem.Integration.SecureAccess.Tools;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Integration.SecureAccess.Extensions
{
	public static class ServiceCollectionExtensions
	{
		public static IServiceCollection AddSecureAccessClients(
			this IServiceCollection services,
			IConfiguration configuration)
		{
			// 1) Load endpoint URL
			var endpoint = configuration.GetSection("SecureAccess")["Endpoint"]
						   ?? throw new InvalidOperationException("Missing SecureAccess:Endpoint");

			// 2) Configure reusable BasicHttpBinding
			var binding = new BasicHttpBinding
			{
				MaxReceivedMessageSize = 10_485_760,
				MaxBufferSize = 10_485_760,
				MaxBufferPoolSize = 10_485_760,
				ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas
				{
					MaxDepth = 64,
					MaxStringContentLength = 10_485_760,
					MaxArrayLength = 10_485_760,
					MaxBytesPerRead = 4096,
					MaxNameTableCharCount = 16_384
				}
			};

			// 3) Register ChannelFactory<T> singletons
			services.AddSingleton(new ChannelFactory<IUserService>(binding, new EndpointAddress(endpoint)));
			services.AddSingleton(new ChannelFactory<IMFAService>(binding, new EndpointAddress(endpoint)));
			services.AddSingleton(new ChannelFactory<IAccessService>(binding, new EndpointAddress(endpoint)));
			services.AddSingleton(new ChannelFactory<IEmployeeService>(binding, new EndpointAddress(endpoint)));

			// 4) Register scoped proxies
			services.AddScoped<IUserService>(sp => sp.GetRequiredService<ChannelFactory<IUserService>>().CreateChannel());
			services.AddScoped<IMFAService>(sp => sp.GetRequiredService<ChannelFactory<IMFAService>>().CreateChannel());
			services.AddScoped<IAccessService>(sp => sp.GetRequiredService<ChannelFactory<IAccessService>>().CreateChannel());
			services.AddScoped<IEmployeeService>(sp => sp.GetRequiredService<ChannelFactory<IEmployeeService>>().CreateChannel());

			services.AddHttpContextAccessor();
			services.AddSingleton<IBrowserTools, BrowserTools>();
			services.AddScoped<IAccountService, AccountService>();
			return services;
		}

		public static IServiceCollection AddApplicationServices(this IServiceCollection services)
		{
			services.AddScoped<IAccountService, AccountService>();
			return services;
		}
	}
}
