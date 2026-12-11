namespace SmartMeterApi.Domain.Entities;

/// <summary>
/// Fill level of the water-softener salt tank as a percentage (0.00 – 100.00).
/// The sensor sits above the salt, so a short distance means a full tank:
/// <c>minDistance</c> maps to 100% and <c>maxDistance</c> maps to 0%.
/// </summary>
public sealed record WaterSoftenerCapacity(double Percentage)
{
    public static WaterSoftenerCapacity FromDistance(double distance, double minDistance, double maxDistance)
    {
        if (!double.IsFinite(distance))
        {
            throw new ArgumentOutOfRangeException(nameof(distance), distance, "Distance must be a finite number.");
        }

        if (maxDistance <= minDistance)
        {
            throw new ArgumentOutOfRangeException(nameof(maxDistance), maxDistance, "Max distance must be greater than min distance.");
        }

        var percentage = (maxDistance - distance) / (maxDistance - minDistance) * 100;

        return new WaterSoftenerCapacity(Math.Round(Math.Clamp(percentage, 0, 100), 2, MidpointRounding.AwayFromZero));
    }
}
