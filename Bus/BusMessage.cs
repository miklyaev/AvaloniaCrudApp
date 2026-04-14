namespace Bus;

public interface IBusMessage
{
    string Content { get; set; }
    string Timestamp { get; set; }
}

public class BusMessage : IBusMessage
{
    public string Content { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}
