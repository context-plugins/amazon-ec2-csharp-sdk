using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether the NAT gateway supports public or private connectivity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectivityTypeNatGateway>))]
public sealed class ConnectivityTypeNatGateway : OpenStringEnum<ConnectivityTypeNatGateway>
{
    private ConnectivityTypeNatGateway(string value) : base(value)
    {
    }

    public static readonly ConnectivityTypeNatGateway Private = new("private");

    public static readonly ConnectivityTypeNatGateway Public = new("public");

    public TResult Match<TResult>(Func<TResult> onPrivate, Func<TResult> onPublic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Private => onPrivate(),
            _ when this == Public => onPublic(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrivate, Action onPublic, Action<string> otherwise)
    {
        if (this == Private) onPrivate();
        else if (this == Public) onPublic();
        else otherwise(Value);
    }
}
