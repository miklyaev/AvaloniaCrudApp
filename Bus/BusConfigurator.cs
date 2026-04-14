using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bus;

public static class BusConfigurator
{
    public static void AddBusServices(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqSettings = configuration.GetSection("RabbitMq").Get<RabbitMqSettings>();
        
        if (rabbitMqSettings == null) return;

        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitMqSettings.HostName, h =>
                {
                    h.Username(rabbitMqSettings.UserName);
                    h.Password(rabbitMqSettings.Password);
                });

                if (rabbitMqSettings.PRODUCER)
                {
                    cfg.Message<IBusMessage>(m => m.SetEntityName(rabbitMqSettings.EXCHANGE));
                    cfg.Publish<IBusMessage>(p => p.ExchangeType = "fanout");
                }
                
                cfg.ReceiveEndpoint(rabbitMqSettings.QUEUE, e =>
                {
                    e.ConfigureConsumeTopology = false;
                    e.Bind(rabbitMqSettings.EXCHANGE, b =>
                    {
                        b.ExchangeType = "fanout";
                    });
                });

                cfg.ConfigureEndpoints(context);
            });
        });
        services.AddScoped<IBusService, BusService>();
    }
}
