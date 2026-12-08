using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the routing policy registration. Valid values: pending-activate | activate-failed | create-in-progress | create-complete | update-in-progress | update-complete | delete-in-progress | delete-complete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateIpamRoutingPolicyRegistration>))]
public sealed class StateIpamRoutingPolicyRegistration : OpenStringEnum<StateIpamRoutingPolicyRegistration>
{
    private StateIpamRoutingPolicyRegistration(string value) : base(value)
    {
    }

    public static readonly StateIpamRoutingPolicyRegistration PendingActivate = new("pending-activate");

    public static readonly StateIpamRoutingPolicyRegistration ActivateFailed = new("activate-failed");

    public static readonly StateIpamRoutingPolicyRegistration CreateInProgress = new("create-in-progress");

    public static readonly StateIpamRoutingPolicyRegistration CreateComplete = new("create-complete");

    public static readonly StateIpamRoutingPolicyRegistration UpdateInProgress = new("update-in-progress");

    public static readonly StateIpamRoutingPolicyRegistration UpdateComplete = new("update-complete");

    public static readonly StateIpamRoutingPolicyRegistration DeleteInProgress = new("delete-in-progress");

    public static readonly StateIpamRoutingPolicyRegistration DeleteComplete = new("delete-complete");

    public TResult Match<TResult>(Func<TResult> onPendingActivate,
        Func<TResult> onActivateFailed,
        Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateComplete,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingActivate => onPendingActivate(),
            _ when this == ActivateFailed => onActivateFailed(),
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateComplete => onUpdateComplete(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingActivate,
        Action onActivateFailed,
        Action onCreateInProgress,
        Action onCreateComplete,
        Action onUpdateInProgress,
        Action onUpdateComplete,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action<string> otherwise)
    {
        if (this == PendingActivate) onPendingActivate();
        else if (this == ActivateFailed) onActivateFailed();
        else if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateComplete) onUpdateComplete();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else otherwise(Value);
    }
}
