using FastEndpoints;
using MediatR;
using SmartMeterApi.Application.WaterSoftener.AddWaterSoftenerData;

namespace SmartMeterApi.Api.Endpoints;

public sealed class PostWaterSoftenerDataEndpoint(ISender sender) : Endpoint<WaterSoftenerDataRequest>
{
    public override void Configure()
    {
        Post("/api/watersoftener/upload");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Upload a water softener salt-level distance reading";
            s.Description = "Converts the distance to a fill percentage (0.00–100.00) between the configured min (full) and max (empty) distance and writes it to `water_softener_data`.";
            s.Responses[204] = "Reading stored";
        });
    }

    public override async Task HandleAsync(WaterSoftenerDataRequest req, CancellationToken ct)
    {
        // Not linked to the request-abort token: once a reading has arrived, store it even if the
        // device hangs up early (e.g. it times out during a slow cold start). The InfluxDB client
        // enforces its own write timeout.
        await sender.Send(new AddWaterSoftenerDataCommand(req), CancellationToken.None);
        await Send.NoContentAsync(ct);
    }
}
