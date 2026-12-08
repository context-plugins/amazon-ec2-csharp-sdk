using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Reserved Instance offering type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OfferingTypeVariantLrfedt>))]
public sealed class OfferingTypeVariantLrfedt : OpenStringEnum<OfferingTypeVariantLrfedt>
{
    private OfferingTypeVariantLrfedt(string value) : base(value)
    {
    }

    public static readonly OfferingTypeVariantLrfedt HeavyUtilization = new("Heavy Utilization");

    public static readonly OfferingTypeVariantLrfedt MediumUtilization = new("Medium Utilization");

    public static readonly OfferingTypeVariantLrfedt LightUtilization = new("Light Utilization");

    public static readonly OfferingTypeVariantLrfedt NoUpfront = new("No Upfront");

    public static readonly OfferingTypeVariantLrfedt PartialUpfront = new("Partial Upfront");

    public static readonly OfferingTypeVariantLrfedt AllUpfront = new("All Upfront");

    public TResult Match<TResult>(Func<TResult> onHeavyUtilization,
        Func<TResult> onMediumUtilization,
        Func<TResult> onLightUtilization,
        Func<TResult> onNoUpfront,
        Func<TResult> onPartialUpfront,
        Func<TResult> onAllUpfront,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HeavyUtilization => onHeavyUtilization(),
            _ when this == MediumUtilization => onMediumUtilization(),
            _ when this == LightUtilization => onLightUtilization(),
            _ when this == NoUpfront => onNoUpfront(),
            _ when this == PartialUpfront => onPartialUpfront(),
            _ when this == AllUpfront => onAllUpfront(),
            _ => otherwise(Value)
        };

    public void Match(Action onHeavyUtilization,
        Action onMediumUtilization,
        Action onLightUtilization,
        Action onNoUpfront,
        Action onPartialUpfront,
        Action onAllUpfront,
        Action<string> otherwise)
    {
        if (this == HeavyUtilization) onHeavyUtilization();
        else if (this == MediumUtilization) onMediumUtilization();
        else if (this == LightUtilization) onLightUtilization();
        else if (this == NoUpfront) onNoUpfront();
        else if (this == PartialUpfront) onPartialUpfront();
        else if (this == AllUpfront) onAllUpfront();
        else otherwise(Value);
    }
}
