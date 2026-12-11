using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using SmartMeterApi.Application.Abstractions;
using SmartMeterApi.Application.WaterSoftener;
using SmartMeterApi.Application.WaterSoftener.AddWaterSoftenerData;
using SmartMeterApi.Domain.Entities;

namespace SmartMeterApi.UnitTests;

public class WaterSoftenerDataTests
{
    [Theory]
    [InlineData(10, 10, 80, 100)]      // at min distance -> full
    [InlineData(80, 10, 80, 0)]        // at max distance -> empty
    [InlineData(45, 10, 80, 50)]       // halfway
    [InlineData(20, 10, 80, 85.71)]    // 85.714… rounded to 2 decimals
    [InlineData(5, 10, 80, 100)]       // closer than min -> clamped
    [InlineData(95, 10, 80, 0)]        // further than max -> clamped
    [InlineData(25, 0, 100, 75)]
    public void FromDistance_returns_fill_percentage_between_min_and_max(
        double distance, double min, double max, double expected) =>
        Assert.Equal(expected, WaterSoftenerCapacity.FromDistance(distance, min, max).Percentage);

    [Fact]
    public void FromDistance_rounds_to_two_decimals() =>
        Assert.Equal(66.67, WaterSoftenerCapacity.FromDistance(1, 0, 3).Percentage);

    [Theory]
    [InlineData(10, 10)]
    [InlineData(80, 10)]
    public void FromDistance_rejects_max_not_greater_than_min(double min, double max) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => WaterSoftenerCapacity.FromDistance(20, min, max));

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void FromDistance_rejects_non_finite_distance(double distance) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => WaterSoftenerCapacity.FromDistance(distance, 0, 80));

    [Theory]
    [InlineData(10, 80, true)]
    [InlineData(0, 80, true)]
    [InlineData(80, 80, false)]
    [InlineData(90, 80, false)]
    [InlineData(-1, 80, false)]
    [InlineData(0, 0, false)]
    public void Options_validation(double min, double max, bool expectedValid)
    {
        var options = new WaterSoftenerOptions { MinDistance = min, MaxDistance = max };

        var valid = Validator.TryValidateObject(options, new ValidationContext(options), [], validateAllProperties: true);

        Assert.Equal(expectedValid, valid);
    }

    [Fact]
    public async Task Handler_uses_configured_min_and_max()
    {
        var writer = Substitute.For<ITelemetryWriter>();
        var options = Options.Create(new WaterSoftenerOptions { MinDistance = 10, MaxDistance = 80 });
        var handler = new AddWaterSoftenerDataCommandHandler(writer, options, NullLogger<AddWaterSoftenerDataCommandHandler>.Instance);

        await handler.Handle(new AddWaterSoftenerDataCommand(new WaterSoftenerDataRequest { Distance = 45 }), CancellationToken.None);

        await writer.Received(1).WriteWaterSoftenerDataAsync(
            new WaterSoftenerCapacity(50),
            Arg.Any<CancellationToken>());
    }
}
