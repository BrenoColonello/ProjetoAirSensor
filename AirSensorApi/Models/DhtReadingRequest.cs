namespace AirSensorApi.Models;

public sealed class DhtReadingRequest
{
    public string? DeviceId { get; set; }
    public long? Timestamp { get; set; }
    public double? Temperature { get; set; }
    public double? Humidity { get; set; }
}
