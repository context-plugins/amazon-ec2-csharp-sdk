using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The mode of the local gateway route table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode DirectVpcRouting = new("direct-vpc-routing");

    public static readonly Mode Coip = new("coip");

    public TResult Match<TResult>(Func<TResult> onDirectVpcRouting,
        Func<TResult> onCoip,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectVpcRouting => onDirectVpcRouting(),
            _ when this == Coip => onCoip(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectVpcRouting, Action onCoip, Action<string> otherwise)
    {
        if (this == DirectVpcRouting) onDirectVpcRouting();
        else if (this == Coip) onCoip();
        else otherwise(Value);
    }
}
