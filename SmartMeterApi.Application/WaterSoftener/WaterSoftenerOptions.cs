using System.ComponentModel.DataAnnotations;

namespace SmartMeterApi.Application.WaterSoftener;

/// <summary>Bound from the <c>WaterSoftener</c> configuration section (env: <c>WaterSoftener__MinDistance</c>, <c>WaterSoftener__MaxDistance</c>).</summary>
public sealed class WaterSoftenerOptions : IValidatableObject
{
    public const string SectionName = "WaterSoftener";

    /// <summary>Sensor distance when the salt tank is full (reported as 100%).</summary>
    [Range(0, double.MaxValue, ErrorMessage = "WaterSoftener:MinDistance must be zero or greater.")]
    public double MinDistance { get; set; }

    /// <summary>Sensor distance when the salt tank is empty (reported as 0%).</summary>
    [Range(double.Epsilon, double.MaxValue, ErrorMessage = "WaterSoftener:MaxDistance must be greater than zero.")]
    public double MaxDistance { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MaxDistance <= MinDistance)
        {
            yield return new ValidationResult(
                "WaterSoftener:MaxDistance must be greater than WaterSoftener:MinDistance.",
                [nameof(MinDistance), nameof(MaxDistance)]);
        }
    }
}
