using InfluxDB.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SmartMeterApi.Application.Abstractions;
using SmartMeterApi.Application.WaterSoftener;
using SmartMeterApi.Infrastructure.HealthChecks;
using SmartMeterApi.Infrastructure.Influx;

namespace SmartMeterApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<InfluxDbOptions>()
            .Bind(configuration.GetSection(InfluxDbOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<WaterSoftenerOptions>()
            .Bind(configuration.GetSection(WaterSoftenerOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<InfluxDbOptions>>().Value;
            return new InfluxDBClient(options.Url, options.Token);
        });

        services.AddScoped<ITelemetryWriter, InfluxTelemetryWriter>();

        services.AddHealthChecks()
            .AddCheck<InfluxPingHealthCheck>("influxdb", tags: ["ready"]);

        return services;
    }
}
