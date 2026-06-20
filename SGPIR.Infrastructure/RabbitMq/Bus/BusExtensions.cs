using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGPIR.Application.RabbitMq.Contracts.ServiceBus;
using SGPIR.Domain.RabbitMq.Const;
using SGPIR.Domain.RabbitMq.Options;

namespace SGPIR.Infrastructure.RabbitMq.Bus
{
    public static class BusExtensions
    {
        public static void AddBusExt(this IServiceCollection services, IConfiguration configuration)
        {
            var serviceBusOption = configuration.GetSection(nameof(ServiceBusOption)).Get<ServiceBusOption>();
            services.AddScoped<IServiceBus, ServiceBus>();
            services.AddMassTransit(x =>
            {
                x.AddConsumer<UserAddedEventConsumer>();
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(new Uri(serviceBusOption!.Url), h => { });
                    cfg.ReceiveEndpoint(ServiceBusConst.UserAddedEventQueueName,
                        e => { e.ConfigureConsumer<UserAddedEventConsumer>(context); });
                });
            });
        }
    }
}
