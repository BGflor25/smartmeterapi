using FastEndpoints;
using MediatR;
using SmartMeterApi.Application.SmartMeter.AddSmartMeterData;

namespace SmartMeterApi.Api.Endpoints;

public sealed class PostSmartMeterDataEndpoint(ISender sender) : Endpoint<SmartMeterDataRequest>
{
    public override void Configure()
    {
        Post("/api/meterdata/upload");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Upload a smart meter (P1/DSMR) telegram";
            s.Description = "Writes the reading to the `meter_data` measurement in the smart meter bucket.";
            s.Responses[204] = "Reading stored";
        });
    }

    public override async Task HandleAsync(SmartMeterDataRequest req, CancellationToken ct)
    {
        // Not linked to the request-abort token: once a reading has arrived, store it even if the
        // device hangs up early (e.g. it times out during a slow cold start). The InfluxDB client
        // enforces its own write timeout.
        await sender.Send(new AddSmartMeterDataCommand(req), CancellationToken.None);
        await Send.NoContentAsync(ct);
    }
}
