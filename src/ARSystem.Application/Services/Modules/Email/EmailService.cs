using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using ARSystem.Application.Interfaces.Modules.EmailHelper;
using Microsoft.AspNetCore.Http;
using ARSystem.Infrastructure;
using Microsoft.AspNetCore.Connections;
using ARSystem.Domain.Models.ViewModels.Email;
using RabbitMQ.Client;
using Microsoft.Extensions.Configuration;

namespace ARSystem.Application.Services.Modules.EmailHelperService
{
    public class EmailService : IEmailService
    {
        private readonly IHttpContextAccessor _IHttpContextAccessor;
        private readonly IConfiguration _configuration;

        public EmailService(IHttpContextAccessor IHttpContextAccessor, IConfiguration configuration)
        {
            _IHttpContextAccessor = IHttpContextAccessor;
            _configuration = configuration;
        }

        public async Task Send(string strUserID, vmEmailSender _vmEmailSender)
        {

            try
            {
                string message = JsonConvert.SerializeObject(_vmEmailSender);

                var config = _configuration.GetSection("EmailEventQueue");
                string host = config["host"];
                string username = config["username"];
                string password = CryptoHelper.Decrypt(config["password"]);
                int port = int.Parse(config["port"]);
                string vhost = config["vhost"];
                string exchangeName = config["exchangeName"];
                string routeKey = config["routeKey"] + _vmEmailSender.Module.ToLower().Replace(" ", "-").Trim();

                var factory = new ConnectionFactory()
                {
                    HostName = host,
                    UserName = username,
                    Password = password,
                    Port = port,
                    VirtualHost = vhost
                };

                using (var connection = await factory.CreateConnectionAsync())
                using (var channel = await connection.CreateChannelAsync())
                {
                    await channel.ExchangeDeclareAsync(exchangeName, "topic", durable: true, autoDelete: false);

                    var body = Encoding.UTF8.GetBytes(message);

                    await channel.BasicPublishAsync(
                        exchange: exchangeName,
                        routingKey: routeKey,  
                                               
                        body: body             
                    );
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
