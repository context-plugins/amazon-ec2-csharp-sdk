using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the address range. advertised: The address range is being advertised to the internet by Amazon Web Services. deprovisioned: The address range is deprovisioned. failed-deprovision: The request to deprovision the address range was unsuccessful. Ensure that all EIPs from the range have been deallocated and try again. failed-provision: The request to provision the address range was unsuccessful. pending-deprovision: You’ve submitted a request to deprovision an address range and it's pending. pending-provision: You’ve submitted a request to provision an address range and it's pending.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateByoipCidr>))]
public sealed class StateByoipCidr : OpenStringEnum<StateByoipCidr>
{
    private StateByoipCidr(string value) : base(value)
    {
    }

    public static readonly StateByoipCidr Advertised = new("advertised");

    public static readonly StateByoipCidr Deprovisioned = new("deprovisioned");

    public static readonly StateByoipCidr FailedDeprovision = new("failed-deprovision");

    public static readonly StateByoipCidr FailedProvision = new("failed-provision");

    public static readonly StateByoipCidr PendingAdvertising = new("pending-advertising");

    public static readonly StateByoipCidr PendingDeprovision = new("pending-deprovision");

    public static readonly StateByoipCidr PendingProvision = new("pending-provision");

    public static readonly StateByoipCidr PendingWithdrawal = new("pending-withdrawal");

    public static readonly StateByoipCidr Provisioned = new("provisioned");

    public static readonly StateByoipCidr ProvisionedNotPubliclyAdvertisable = new(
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
