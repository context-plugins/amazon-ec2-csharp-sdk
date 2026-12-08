using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The protocol used by the VPN session.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VpnProtocol>))]
public sealed class VpnProtocol : OpenStringEnum<VpnProtocol>
{
    private VpnProtocol(string value) : base(value)
    {
    }

    public static readonly VpnProtocol Openvpn = new("openvpn");

    public TResult Match<TResult>(Func<TResult> onOpenvpn, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Openvpn => onOpenvpn(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpenvpn, Action<string> otherwise)
    {
        if (this == Openvpn) onOpenvpn();
        else otherwise(Value);
    }
}
