namespace AirSensorApi.Models;

public sealed class DhtReading
{
    public string? DeviceId { get; set; }
    public long? Timestamp { get; set; }
    public double? Temperature { get; set; }
    public double? Humidity { get; set; }
    public DateTimeOffset ReceivedAt { get; set; }
}
