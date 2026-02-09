// SampleWebApp — A minimal .NET application with real NuGet dependencies.
// This project exists to demonstrate SBOM generation and CRA validation.
//
// Generate its SBOM:
//   dotnet CycloneDX SampleWebApp.csproj -o sbom/ --output-format json --filename bom.json
//
// Then validate the generated SBOM with the CRA Validator sample.

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using Polly;
using Serilog;
using Serilog.Sinks.SystemConsole;

var builder = Host.CreateDefaultBuilder(args);

builder.UseSerilog((context, config) =>
{
    config.WriteTo.Console();
});

builder.ConfigureServices(services =>
{
    services.AddSingleton<OrderService>();
});

using var host = builder.Build();

var orderService = host.Services.GetRequiredService<OrderService>();
var order = orderService.CreateOrder("Widget", 3);
var json = JsonConvert.SerializeObject(order, Formatting.Indented);

Log.Information("Order created: {Json}", json);

Console.WriteLine("SampleWebApp is running.");
Console.WriteLine($"Order: {json}");

// Simple service class
public class OrderService
{
    private readonly ResiliencePipeline _pipeline;

    public OrderService()
    {
        _pipeline = new ResiliencePipelineBuilder()
            .AddRetry(new Polly.Retry.RetryStrategyOptions
            {
                MaxRetryAttempts = 3
            })
            .Build();
    }

    public Order CreateOrder(string product, int quantity)
    {
        return _pipeline.Execute(() => new Order
        {
            Id = Guid.NewGuid(),
            Product = product,
            Quantity = quantity,
            CreatedAt = DateTime.UtcNow
        });
    }
}

public class Order
{
    public Guid Id { get; set; }
    public string Product { get; set; } = "";
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; }
}
