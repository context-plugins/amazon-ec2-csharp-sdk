using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates the type of instance launches that the Capacity Reservation accepts. The options include: open - The Capacity Reservation automatically matches all instances that have matching attributes (instance type, platform, and Availability Zone). Instances that have matching attributes run in the Capacity Reservation automatically without specifying any additional parameters. targeted - The Capacity Reservation only accepts instances that have matching attributes (instance type, platform, and Availability Zone), and explicitly target the Capacity Reservation. This ensures that only permitted
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceMatchCriteriaVariantAjwblb>))]
public sealed class InstanceMatchCriteriaVariantAjwblb : OpenStringEnum<InstanceMatchCriteriaVariantAjwblb>
{
    private InstanceMatchCriteriaVariantAjwblb(string value) : base(value)
    {
    }

    public static readonly InstanceMatchCriteriaVariantAjwblb Open = new("open");

    public static readonly InstanceMatchCriteriaVariantAjwblb Targeted = new("targeted");

    public TResult Match<TResult>(Func<TResult> onOpen, Func<TResult> onTargeted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Targeted => onTargeted(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onTargeted, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Targeted) onTargeted();
        else otherwise(Value);
    }
}
