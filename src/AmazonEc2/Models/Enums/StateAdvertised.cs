using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the BYOIP CIDR. Possible values: advertised - The CIDR is being advertised. deprovisioned - The CIDR has been deprovisioned. failed-deprovision - Deprovisioning failed. failed-provision - Provisioning failed. pending-deprovision - Deprovisioning is in progress. pending-provision - Provisioning is in progress. provisioned - The CIDR is provisioned. provisioned-not-publicly-advertisable - The CIDR is provisioned but not publicly advertisable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAdvertised>))]
public sealed class StateAdvertised : OpenStringEnum<StateAdvertised>
{
    private StateAdvertised(string value) : base(value)
    {
    }

    public static readonly StateAdvertised Advertised = new("advertised");

    public static readonly StateAdvertised Deprovisioned = new("deprovisioned");

    public static readonly StateAdvertised FailedDeprovision = new("failed-deprovision");

    public static readonly StateAdvertised FailedProvision = new("failed-provision");

    public static readonly StateAdvertised PendingAdvertising = new("pending-advertising");

    public static readonly StateAdvertised PendingDeprovision = new("pending-deprovision");

    public static readonly StateAdvertised PendingProvision = new("pending-provision");

    public static readonly StateAdvertised PendingWithdrawal = new("pending-withdrawal");

    public static readonly StateAdvertised Provisioned = new("provisioned");

    public static readonly StateAdvertised ProvisionedNotPubliclyAdvertisable = new(
        "provisioned-not-publicly-advertisable");

    public TResult Match<TResult>(Func<TResult> onAdvertised,
        Func<TResult> onDeprovisioned,
        Func<TResult> onFailedDeprovision,
        Func<TResult> onFailedProvision,
        Func<TResult> onPendingAdvertising,
        Func<TResult> onPendingDeprovision,
        Func<TResult> onPendingProvision,
        Func<TResult> onPendingWithdrawal,
        Func<TResult> onProvisioned,
        Func<TResult> onProvisionedNotPubliclyAdvertisable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Advertised => onAdvertised(),
            _ when this == Deprovisioned => onDeprovisioned(),
            _ when this == FailedDeprovision => onFailedDeprovision(),
            _ when this == FailedProvision => onFailedProvision(),
            _ when this == PendingAdvertising => onPendingAdvertising(),
            _ when this == PendingDeprovision => onPendingDeprovision(),
            _ when this == PendingProvision => onPendingProvision(),
            _ when this == PendingWithdrawal => onPendingWithdrawal(),
            _ when this == Provisioned => onProvisioned(),
            _ when this == ProvisionedNotPubliclyAdvertisable => onProvisionedNotPubliclyAdvertisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdvertised,
        Action onDeprovisioned,
        Action onFailedDeprovision,
        Action onFailedProvision,
        Action onPendingAdvertising,
        Action onPendingDeprovision,
        Action onPendingProvision,
        Action onPendingWithdrawal,
        Action onProvisioned,
        Action onProvisionedNotPubliclyAdvertisable,
        Action<string> otherwise)
    {
        if (this == Advertised) onAdvertised();
        else if (this == Deprovisioned) onDeprovisioned();
        else if (this == FailedDeprovision) onFailedDeprovision();
        else if (this == FailedProvision) onFailedProvision();
        else if (this == PendingAdvertising) onPendingAdvertising();
        else if (this == PendingDeprovision) onPendingDeprovision();
        else if (this == PendingProvision) onPendingProvision();
        else if (this == PendingWithdrawal) onPendingWithdrawal();
        else if (this == Provisioned) onProvisioned();
        else if (this == ProvisionedNotPubliclyAdvertisable) onProvisionedNotPubliclyAdvertisable();
        else otherwise(Value);
    }
}
