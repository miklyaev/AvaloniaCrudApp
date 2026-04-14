using System.Threading.Tasks;
using MassTransit;

namespace Bus;

public class BusService : IBusService
{
    private readonly IPublishEndpoint _publishEndpoint;

    public BusService(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task SendMessageAsync<T>(T message) where T : class
    {
        await _publishEndpoint.Publish(message);
    }
}
