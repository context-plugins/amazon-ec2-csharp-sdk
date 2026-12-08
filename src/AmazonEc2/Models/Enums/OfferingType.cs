using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Reserved Instance offering type. If you are using tools that predate the 2011-11-01 API version, you only have access to the Medium Utilization Reserved Instance offering type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OfferingType>))]
public sealed class OfferingType : OpenStringEnum<OfferingType>
{
    private OfferingType(string value) : base(value)
    {
    }

    public static readonly OfferingType HeavyUtilization = new("Heavy Utilization");

    public static readonly OfferingType MediumUtilization = new("Medium Utilization");

    public static readonly OfferingType LightUtilization = new("Light Utilization");

    public static readonly OfferingType NoUpfront = new("No Upfront");

    public static readonly OfferingType PartialUpfront = new("Partial Upfront");

    public static readonly OfferingType AllUpfront = new("All Upfront");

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
