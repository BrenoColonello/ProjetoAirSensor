using System.Collections.Concurrent;
using AirSensorApi.Models;

namespace AirSensorApi.Services;

public sealed class InMemoryReadingStore : IReadingStore
{
    private readonly ConcurrentQueue<DhtReading> _readings = new();
    private readonly int _maxReadings;

    public InMemoryReadingStore(int maxReadings = 500)
    {
        _maxReadings = maxReadings;
    }

    public void Add(DhtReading reading)
    {
        _readings.Enqueue(reading);

        while (_readings.Count > _maxReadings && _readings.TryDequeue(out _))
        {
        }
    }

    public bool TryGetLatest(out DhtReading? reading)
    {
        var snapshot = _readings.ToArray();
        if (snapshot.Length == 0)
        {
            reading = null;
            return false;
        }

        reading = snapshot[^1];
        return true;
    }
}
