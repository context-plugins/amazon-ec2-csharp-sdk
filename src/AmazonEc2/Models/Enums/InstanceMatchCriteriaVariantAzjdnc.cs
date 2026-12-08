using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The matching criteria (instance eligibility) that you want to use in the modified Capacity Reservation. If you change the instance eligibility of an existing Capacity Reservation from targeted to open, any running instances that match the attributes of the Capacity Reservation, have the CapacityReservationPreference set to open, and are not yet running in the Capacity Reservation, will automatically use the modified Capacity Reservation. To modify the instance eligibility, the Capacity Reservation must be completely idle (zero usage).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceMatchCriteriaVariantAzjdnc>))]
public sealed class InstanceMatchCriteriaVariantAzjdnc : OpenStringEnum<InstanceMatchCriteriaVariantAzjdnc>
{
    private InstanceMatchCriteriaVariantAzjdnc(string value) : base(value)
    {
    }

    public static readonly InstanceMatchCriteriaVariantAzjdnc Open = new("open");

    public static readonly InstanceMatchCriteriaVariantAzjdnc Targeted = new("targeted");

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
