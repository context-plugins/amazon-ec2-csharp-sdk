using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The target network type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkType>))]
public sealed class NetworkType : OpenStringEnum<NetworkType>
{
    private NetworkType(string value) : base(value)
    {
    }

    public static readonly NetworkType Vpc = new("vpc");

    public TResult Match<TResult>(Func<TResult> onVpc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vpc => onVpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpc, Action<string> otherwise)
    {
        if (this == Vpc) onVpc();
        else otherwise(Value);
    }
}
