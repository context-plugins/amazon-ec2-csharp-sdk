using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The method for verifying control of a public IP address range. Defaults to remarks-x509 if not specified. This option only applies to IPv4 and IPv6 pools in the public scope.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VerificationMethod>))]
public sealed class VerificationMethod : OpenStringEnum<VerificationMethod>
{
    private VerificationMethod(string value) : base(value)
    {
    }

    public static readonly VerificationMethod RemarksX509 = new("remarks-x509");

    public static readonly VerificationMethod DnsToken = new("dns-token");

    public TResult Match<TResult>(Func<TResult> onRemarksX509,
        Func<TResult> onDnsToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RemarksX509 => onRemarksX509(),
            _ when this == DnsToken => onDnsToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onRemarksX509, Action onDnsToken, Action<string> otherwise)
    {
        if (this == RemarksX509) onRemarksX509();
        else if (this == DnsToken) onDnsToken();
        else otherwise(Value);
    }
}
