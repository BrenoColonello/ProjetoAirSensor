# AirSensor API

Simple ASP.NET Core Web API (net8.0) to receive temperature and humidity readings from an ESP32 simulator.

## Run

```bash
dotnet run --project .\AirSensorApi\AirSensorApi.csproj
```

By default (Development), it listens on:
- http://localhost:5015
- https://localhost:7275

## Endpoints

### POST /api/dht
Receives a reading.

Example JSON payload:

```json
{
  "deviceId": "esp32-01",
  "timestamp": 123456,
  "temperature": 23.45,
  "humidity": 61.23
}
```

### GET /api/dht
Returns the latest reading (in-memory).

## Notes
- Data is stored in memory only for now.
- JSON property names are case-insensitive, so your ESP32 payload with "deviceid" works.
