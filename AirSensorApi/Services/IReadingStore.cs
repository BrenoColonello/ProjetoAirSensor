using AirSensorApi.Models;

namespace AirSensorApi.Services;

public interface IReadingStore
{
    void Add(DhtReading reading);
    bool TryGetLatest(out DhtReading? reading);
}
