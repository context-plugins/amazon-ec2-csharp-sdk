using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The provisioning state of the BYOASN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateByoasn>))]
public sealed class StateByoasn : OpenStringEnum<StateByoasn>
{
    private StateByoasn(string value) : base(value)
    {
    }

    public static readonly StateByoasn Deprovisioned = new("deprovisioned");

    public static readonly StateByoasn FailedDeprovision = new("failed-deprovision");

    public static readonly StateByoasn FailedProvision = new("failed-provision");

    public static readonly StateByoasn PendingDeprovision = new("pending-deprovision");

    public static readonly StateByoasn PendingProvision = new("pending-provision");

    public static readonly StateByoasn Provisioned = new("provisioned");

    public TResult Match<TResult>(Func<TResult> onDeprovisioned,
        Func<TResult> onFailedDeprovision,
        Func<TResult> onFailedProvision,
        Func<TResult> onPendingDeprovision,
        Func<TResult> onPendingProvision,
        Func<TResult> onProvisioned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Deprovisioned => onDeprovisioned(),
            _ when this == FailedDeprovision => onFailedDeprovision(),
            _ when this == FailedProvision => onFailedProvision(),
            _ when this == PendingDeprovision => onPendingDeprovision(),
            _ when this == PendingProvision => onPendingProvision(),
            _ when this == Provisioned => onProvisioned(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeprovisioned,
        Action onFailedDeprovision,
        Action onFailedProvision,
        Action onPendingDeprovision,
        Action onPendingProvision,
        Action onProvisioned,
        Action<string> otherwise)
    {
        if (this == Deprovisioned) onDeprovisioned();
        else if (this == FailedDeprovision) onFailedDeprovision();
        else if (this == FailedProvision) onFailedProvision();
        else if (this == PendingDeprovision) onPendingDeprovision();
        else if (this == PendingProvision) onPendingProvision();
        else if (this == Provisioned) onProvisioned();
        else otherwise(Value);
    }
}
