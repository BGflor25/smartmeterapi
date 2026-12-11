using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartMeterApi.Application.Abstractions;
using SmartMeterApi.Domain.Entities;

namespace SmartMeterApi.Application.WaterSoftener.AddWaterSoftenerData;

internal sealed class AddWaterSoftenerDataCommandHandler(
    ITelemetryWriter writer,
    IOptions<WaterSoftenerOptions> options,
    ILogger<AddWaterSoftenerDataCommandHandler> logger) : IRequestHandler<AddWaterSoftenerDataCommand>
{
    public async Task Handle(AddWaterSoftenerDataCommand request, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var capacity = WaterSoftenerCapacity.FromDistance(request.Data.Distance, settings.MinDistance, settings.MaxDistance);

        await writer.WriteWaterSoftenerDataAsync(capacity, cancellationToken);
        logger.LogInformation("Water softener data written ({Percentage:F2}%)", capacity.Percentage);
    }
}
