using AirSensorApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IReadingStore, InMemoryReadingStore>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
