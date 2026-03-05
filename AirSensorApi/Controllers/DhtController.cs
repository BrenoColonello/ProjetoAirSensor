using AirSensorApi.Models;
using AirSensorApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AirSensorApi.Controllers;

[ApiController]
[Route("api/dht")]
public sealed class DhtController : ControllerBase
{
    private readonly IReadingStore _store;

    public DhtController(IReadingStore store)
    {
        _store = store;
    }

    [HttpPost]
    public IActionResult Post([FromBody] DhtReadingRequest input)
    {
        var reading = new DhtReading
        {
            DeviceId = input.DeviceId,
            Timestamp = input.Timestamp,
            Temperature = input.Temperature,
            Humidity = input.Humidity,
            ReceivedAt = DateTimeOffset.UtcNow
        };

        _store.Add(reading);

        return Ok(new { message = "received" });
    }

    [HttpGet]
    public IActionResult Get()
    {
        if (!_store.TryGetLatest(out var reading))
        {
            return NotFound(new { message = "no data" });
        }

        return Ok(reading);
    }
}
