using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The attachment state. Note that the initiating state has been deprecated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateTransitGatewayAttachment>))]
public sealed class StateTransitGatewayAttachment : OpenStringEnum<StateTransitGatewayAttachment>
{
    private StateTransitGatewayAttachment(string value) : base(value)
    {
    }

    public static readonly StateTransitGatewayAttachment Initiating = new("initiating");

    public static readonly StateTransitGatewayAttachment InitiatingRequest = new("initiatingRequest");

    public static readonly StateTransitGatewayAttachment PendingAcceptance = new("pendingAcceptance");

    public static readonly StateTransitGatewayAttachment RollingBack = new("rollingBack");

    public static readonly StateTransitGatewayAttachment Pending = new("pending");

    public static readonly StateTransitGatewayAttachment Available = new("available");

    public static readonly StateTransitGatewayAttachment Modifying = new("modifying");

    public static readonly StateTransitGatewayAttachment Deleting = new("deleting");

    public static readonly StateTransitGatewayAttachment Deleted = new("deleted");

    public static readonly StateTransitGatewayAttachment Failed = new("failed");

    public static readonly StateTransitGatewayAttachment Rejected = new("rejected");

    public static readonly StateTransitGatewayAttachment Rejecting = new("rejecting");

    public static readonly StateTransitGatewayAttachment Failing = new("failing");

    public TResult Match<TResult>(Func<TResult> onInitiating,
        Func<TResult> onInitiatingRequest,
        Func<TResult> onPendingAcceptance,
        Func<TResult> onRollingBack,
        Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onModifying,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onFailed,
        Func<TResult> onRejected,
        Func<TResult> onRejecting,
        Func<TResult> onFailing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initiating => onInitiating(),
            _ when this == InitiatingRequest => onInitiatingRequest(),
            _ when this == PendingAcceptance => onPendingAcceptance(),
            _ when this == RollingBack => onRollingBack(),
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Modifying => onModifying(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failed => onFailed(),
            _ when this == Rejected => onRejected(),
            _ when this == Rejecting => onRejecting(),
            _ when this == Failing => onFailing(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiating,
        Action onInitiatingRequest,
        Action onPendingAcceptance,
        Action onRollingBack,
        Action onPending,
        Action onAvailable,
        Action onModifying,
        Action onDeleting,
        Action onDeleted,
        Action onFailed,
        Action onRejected,
        Action onRejecting,
        Action onFailing,
        Action<string> otherwise)
    {
        if (this == Initiating) onInitiating();
        else if (this == InitiatingRequest) onInitiatingRequest();
        else if (this == PendingAcceptance) onPendingAcceptance();
        else if (this == RollingBack) onRollingBack();
        else if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Modifying) onModifying();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Failed) onFailed();
        else if (this == Rejected) onRejected();
        else if (this == Rejecting) onRejecting();
        else if (this == Failing) onFailing();
        else otherwise(Value);
    }
}
