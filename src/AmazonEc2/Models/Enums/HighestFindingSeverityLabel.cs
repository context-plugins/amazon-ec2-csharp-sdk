using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The highest severity among the AMI's Amazon Inspector findings, whether or not a fix is available. The valid values are the following Amazon Inspector severity levels, which correspond to CVSS score ranges: informational - CVSS score of 0. low - CVSS score of 0.1 to 3.9. medium - CVSS score of 4.0 to 6.9. high - CVSS score of 7.0 to 8.9. critical - CVSS score of 9.0 to 10.0. For more information, see Software package vulnerability severity in the Amazon Inspector User Guide. This value is present only if the AMI has at least one finding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HighestFindingSeverityLabel>))]
public sealed class HighestFindingSeverityLabel : OpenStringEnum<HighestFindingSeverityLabel>
{
    private HighestFindingSeverityLabel(string value) : base(value)
    {
    }

    public static readonly HighestFindingSeverityLabel Informational = new("informational");

    public static readonly HighestFindingSeverityLabel Low = new("low");

    public static readonly HighestFindingSeverityLabel Medium = new("medium");

    public static readonly HighestFindingSeverityLabel High = new("high");

    public static readonly HighestFindingSeverityLabel Critical = new("critical");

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
