using EngineeringLab.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<TransientProbe>();

builder.Services.AddScoped<ScopedProbe>();

builder.Services.AddSingleton<SingletonProbe>();

builder.Services.AddScoped<IOrderRepository, InMemoryOrderRepository>();

builder.Services.AddScoped<IOrderService, OrderService>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Custom request logging middleware
app.Use(async (context, next) =>
{
    Console.WriteLine(
        $"--> Incoming: {context.Request.Method} {context.Request.Path}");

    await next();

    Console.WriteLine(
        $"<-- Outgoing: {context.Response.StatusCode}");
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/di-test", (
    TransientProbe transient1,
    TransientProbe transient2,
    ScopedProbe scoped1,
    ScopedProbe scoped2,
    SingletonProbe singleton1,
    SingletonProbe singleton2) =>
{
    return Results.Ok(new
    {
        Transient = new
        {
            First = transient1.Id,
            Second = transient2.Id
        },

        Scoped = new
        {
            First = scoped1.Id,
            Second = scoped2.Id
        },

        Singleton = new
        {
            First = singleton1.Id,
            Second = singleton2.Id
        }
    });
});

app.MapGet("/orders/{id}", (int id, IOrderService orderService) =>
{
    var status = orderService.GetOrderStatus(id);

    return Results.Ok(new
    {
        OrderId = id,
        Status = status
    });
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public partial class Program { }
