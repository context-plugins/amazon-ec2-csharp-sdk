using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Availability Zone, Local Zone, or Wavelength Zone. The possible values are available, unavailable, and constrained.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAvailabilityZone>))]
public sealed class StateAvailabilityZone : OpenStringEnum<StateAvailabilityZone>
{
    private StateAvailabilityZone(string value) : base(value)
    {
    }

    public static readonly StateAvailabilityZone Available = new("available");

    public static readonly StateAvailabilityZone Information = new("information");

    public static readonly StateAvailabilityZone Impaired = new("impaired");

    public static readonly StateAvailabilityZone Unavailable = new("unavailable");

    public static readonly StateAvailabilityZone Constrained = new("constrained");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onInformation,
        Func<TResult> onImpaired,
        Func<TResult> onUnavailable,
        Func<TResult> onConstrained,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Information => onInformation(),
            _ when this == Impaired => onImpaired(),
            _ when this == Unavailable => onUnavailable(),
            _ when this == Constrained => onConstrained(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onInformation,
        Action onImpaired,
        Action onUnavailable,
        Action onConstrained,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Information) onInformation();
        else if (this == Impaired) onImpaired();
        else if (this == Unavailable) onUnavailable();
        else if (this == Constrained) onConstrained();
        else otherwise(Value);
    }
}
