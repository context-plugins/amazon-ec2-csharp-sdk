using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current provisioning status of the VPN tunnel.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProvisioningStatus>))]
public sealed class ProvisioningStatus : OpenStringEnum<ProvisioningStatus>
{
    private ProvisioningStatus(string value) : base(value)
    {
    }

    public static readonly ProvisioningStatus Available = new("available");

    public static readonly ProvisioningStatus Pending = new("pending");

    public static readonly ProvisioningStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onPending,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Pending => onPending(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onPending, Action onFailed, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Pending) onPending();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
