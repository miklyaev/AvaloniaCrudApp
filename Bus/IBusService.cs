using System.Threading.Tasks;

namespace Bus;

public interface IBusService
{
    Task SendMessageAsync<T>(T message) where T : class;
}
