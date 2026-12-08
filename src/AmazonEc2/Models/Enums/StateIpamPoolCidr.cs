using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the CIDR.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateIpamPoolCidr>))]
public sealed class StateIpamPoolCidr : OpenStringEnum<StateIpamPoolCidr>
{
    private StateIpamPoolCidr(string value) : base(value)
    {
    }

    public static readonly StateIpamPoolCidr PendingProvision = new("pending-provision");

    public static readonly StateIpamPoolCidr Provisioned = new("provisioned");

    public static readonly StateIpamPoolCidr FailedProvision = new("failed-provision");

    public static readonly StateIpamPoolCidr PendingDeprovision = new("pending-deprovision");

    public static readonly StateIpamPoolCidr Deprovisioned = new("deprovisioned");

    public static readonly StateIpamPoolCidr FailedDeprovision = new("failed-deprovision");

    public static readonly StateIpamPoolCidr PendingImport = new("pending-import");

    public static readonly StateIpamPoolCidr FailedImport = new("failed-import");

    public TResult Match<TResult>(Func<TResult> onPendingProvision,
        Func<TResult> onProvisioned,
        Func<TResult> onFailedProvision,
        Func<TResult> onPendingDeprovision,
        Func<TResult> onDeprovisioned,
        Func<TResult> onFailedDeprovision,
        Func<TResult> onPendingImport,
        Func<TResult> onFailedImport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingProvision => onPendingProvision(),
            _ when this == Provisioned => onProvisioned(),
            _ when this == FailedProvision => onFailedProvision(),
            _ when this == PendingDeprovision => onPendingDeprovision(),
            _ when this == Deprovisioned => onDeprovisioned(),
            _ when this == FailedDeprovision => onFailedDeprovision(),
            _ when this == PendingImport => onPendingImport(),
            _ when this == FailedImport => onFailedImport(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingProvision,
        Action onProvisioned,
        Action onFailedProvision,
        Action onPendingDeprovision,
        Action onDeprovisioned,
        Action onFailedDeprovision,
        Action onPendingImport,
        Action onFailedImport,
        Action<string> otherwise)
    {
        if (this == PendingProvision) onPendingProvision();
        else if (this == Provisioned) onProvisioned();
        else if (this == FailedProvision) onFailedProvision();
        else if (this == PendingDeprovision) onPendingDeprovision();
        else if (this == Deprovisioned) onDeprovisioned();
        else if (this == FailedDeprovision) onFailedDeprovision();
        else if (this == PendingImport) onPendingImport();
        else if (this == FailedImport) onFailedImport();
        else otherwise(Value);
    }
}
