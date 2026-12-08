using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The network (vpc).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Domain>))]
public sealed class Domain : OpenStringEnum<Domain>
{
    private Domain(string value) : base(value)
    {
    }

    public static readonly Domain Vpc = new("vpc");

    public static readonly Domain Standard = new("standard");

    public TResult Match<TResult>(Func<TResult> onVpc, Func<TResult> onStandard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vpc => onVpc(),
            _ when this == Standard => onStandard(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpc, Action onStandard, Action<string> otherwise)
    {
        if (this == Vpc) onVpc();
        else if (this == Standard) onStandard();
        else otherwise(Value);
    }
}
