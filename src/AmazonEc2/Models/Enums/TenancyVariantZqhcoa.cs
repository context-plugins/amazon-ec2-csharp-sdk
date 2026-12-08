using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates the tenancy of the Capacity Reservation Fleet. All Capacity Reservations in the Fleet inherit this tenancy. The Capacity Reservation Fleet can have one of the following tenancy settings: default - The Capacity Reservation Fleet is created on hardware that is shared with other Amazon Web Services accounts. dedicated - The Capacity Reservations are created on single-tenant hardware that is dedicated to a single Amazon Web Services account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenancyVariantZqhcoa>))]
public sealed class TenancyVariantZqhcoa : OpenStringEnum<TenancyVariantZqhcoa>
{
    private TenancyVariantZqhcoa(string value) : base(value)
    {
    }

    public static readonly TenancyVariantZqhcoa Default = new("default");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else otherwise(Value);
    }
}
