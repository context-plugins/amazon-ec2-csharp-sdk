using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The interface protocol. Valid values are VLAN and GRE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterfaceProtocol>))]
public sealed class InterfaceProtocol : OpenStringEnum<InterfaceProtocol>
{
    private InterfaceProtocol(string value) : base(value)
    {
    }

    public static readonly InterfaceProtocol Vlan = new("VLAN");

    public static readonly InterfaceProtocol Gre = new("GRE");

    public TResult Match<TResult>(Func<TResult> onVlan, Func<TResult> onGre, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vlan => onVlan(),
            _ when this == Gre => onGre(),
            _ => otherwise(Value)
        };

    public void Match(Action onVlan, Action onGre, Action<string> otherwise)
    {
        if (this == Vlan) onVlan();
        else if (this == Gre) onGre();
        else otherwise(Value);
    }
}
