using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current status of Capacity Manager.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityManagerStatusGetCapacityManagerAttributesResult>))]
public sealed class CapacityManagerStatusGetCapacityManagerAttributesResult : OpenStringEnum<CapacityManagerStatusGetCapacityManagerAttributesResult>
{
    private CapacityManagerStatusGetCapacityManagerAttributesResult(string value) : base(value)
    {
    }

    public static readonly CapacityManagerStatusGetCapacityManagerAttributesResult Enabled = new("enabled");

    public static readonly CapacityManagerStatusGetCapacityManagerAttributesResult Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
