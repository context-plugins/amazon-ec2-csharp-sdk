using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// An error code related to why an IPAM pool CIDR failed to be provisioned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeIpamPoolCidrFailureReason>))]
public sealed class CodeIpamPoolCidrFailureReason : OpenStringEnum<CodeIpamPoolCidrFailureReason>
{
    private CodeIpamPoolCidrFailureReason(string value) : base(value)
    {
    }

    public static readonly CodeIpamPoolCidrFailureReason CidrNotAvailable = new("cidr-not-available");

    public static readonly CodeIpamPoolCidrFailureReason LimitExceeded = new("limit-exceeded");

    public TResult Match<TResult>(Func<TResult> onCidrNotAvailable,
        Func<TResult> onLimitExceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CidrNotAvailable => onCidrNotAvailable(),
            _ when this == LimitExceeded => onLimitExceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onCidrNotAvailable, Action onLimitExceeded, Action<string> otherwise)
    {
        if (this == CidrNotAvailable) onCidrNotAvailable();
        else if (this == LimitExceeded) onLimitExceeded();
        else otherwise(Value);
    }
}
