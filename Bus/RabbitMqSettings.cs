namespace Bus;

public class RabbitMqSettings
{
    public string EXCHANGE { get; set; } = string.Empty;
    public string QUEUE { get; set; } = string.Empty;
    public string HostName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool PRODUCER { get; set; }
}
