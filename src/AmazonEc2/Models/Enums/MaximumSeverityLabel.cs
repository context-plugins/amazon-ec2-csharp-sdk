using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The maximum severity that an AMI's Amazon Inspector findings can have for the AMI to be allowed. Findings count whether or not a fix is available. For example, a value of medium allows AMIs whose highest severity is informational, low, or medium. The valid values are the following Amazon Inspector severity levels, which correspond to CVSS score ranges: informational - CVSS score of 0. low - CVSS score of 0.1 to 3.9. medium - CVSS score of 4.0 to 6.9. high - CVSS score of 7.0 to 8.9. critical - CVSS score of 9.0 to 10.0. For more information, see Software package vulnerability severity in the A
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaximumSeverityLabel>))]
public sealed class MaximumSeverityLabel : OpenStringEnum<MaximumSeverityLabel>
{
    private MaximumSeverityLabel(string value) : base(value)
    {
    }

    public static readonly MaximumSeverityLabel Informational = new("informational");

    public static readonly MaximumSeverityLabel Low = new("low");

    public static readonly MaximumSeverityLabel Medium = new("medium");

    public static readonly MaximumSeverityLabel High = new("high");

    public static readonly MaximumSeverityLabel Critical = new("critical");

    public TResult Match<TResult>(Func<TResult> onInformational,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onCritical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Informational => onInformational(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Critical => onCritical(),
            _ => otherwise(Value)
        };

    public void Match(Action onInformational,
        Action onLow,
        Action onMedium,
        Action onHigh,
        Action onCritical,
        Action<string> otherwise)
    {
        if (this == Informational) onInformational();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Critical) onCritical();
        else otherwise(Value);
    }
}
