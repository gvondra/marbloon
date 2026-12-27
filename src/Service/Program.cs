using Autofac.Extensions.DependencyInjection;
using Marbloon.Service.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Marbloon.Service
{
    public static class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

            // Add services to the container.
            builder.Services.Configure<Settings>(builder.Configuration);
            builder.Services.AddOptions<Settings>();
            builder.Services.AddGrpc();

            WebApplication app = builder.Build();

            // Configure the HTTP request pipeline.
            app.MapGrpcService<LogService>();
            app.MapGrpcService<MetricService>();
            app.MapGrpcService<TraceService>();
            app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");
            app.MapGet("api/HealthCheck", () => "Success");

            await app.RunAsync();
        }
    }
}
