using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the delta. Valid values: pending | published | failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateIpamRoutingPolicyRegistrationDelta>))]
public sealed class StateIpamRoutingPolicyRegistrationDelta : OpenStringEnum<StateIpamRoutingPolicyRegistrationDelta>
{
    private StateIpamRoutingPolicyRegistrationDelta(string value) : base(value)
    {
    }

    public static readonly StateIpamRoutingPolicyRegistrationDelta Pending = new("pending");

    public static readonly StateIpamRoutingPolicyRegistrationDelta Published = new("published");

    public static readonly StateIpamRoutingPolicyRegistrationDelta Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onPublished,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Published => onPublished(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onPublished, Action onFailed, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Published) onPublished();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
