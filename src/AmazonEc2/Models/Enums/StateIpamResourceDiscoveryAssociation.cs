using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The lifecycle state of the association when you associate or disassociate a resource discovery. associate-in-progress - Resource discovery is being associated. associate-complete - Resource discovery association is complete. associate-failed - Resource discovery association has failed. disassociate-in-progress - Resource discovery is being disassociated. disassociate-complete - Resource discovery disassociation is complete. disassociate-failed - Resource discovery disassociation has failed. isolate-in-progress - Amazon Web Services account that created the resource discovery association has be
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateIpamResourceDiscoveryAssociation>))]
public sealed class StateIpamResourceDiscoveryAssociation : OpenStringEnum<StateIpamResourceDiscoveryAssociation>
{
    private StateIpamResourceDiscoveryAssociation(string value) : base(value)
    {
    }

    public static readonly StateIpamResourceDiscoveryAssociation AssociateInProgress = new("associate-in-progress");

    public static readonly StateIpamResourceDiscoveryAssociation AssociateComplete = new("associate-complete");

    public static readonly StateIpamResourceDiscoveryAssociation AssociateFailed = new("associate-failed");

    public static readonly StateIpamResourceDiscoveryAssociation DisassociateInProgress = new(
        "disassociate-in-progress");

    public static readonly StateIpamResourceDiscoveryAssociation DisassociateComplete = new("disassociate-complete");

    public static readonly StateIpamResourceDiscoveryAssociation DisassociateFailed = new("disassociate-failed");

    public static readonly StateIpamResourceDiscoveryAssociation IsolateInProgress = new("isolate-in-progress");

    public static readonly StateIpamResourceDiscoveryAssociation IsolateComplete = new("isolate-complete");

    public static readonly StateIpamResourceDiscoveryAssociation RestoreInProgress = new("restore-in-progress");

    public TResult Match<TResult>(Func<TResult> onAssociateInProgress,
        Func<TResult> onAssociateComplete,
        Func<TResult> onAssociateFailed,
        Func<TResult> onDisassociateInProgress,
        Func<TResult> onDisassociateComplete,
        Func<TResult> onDisassociateFailed,
        Func<TResult> onIsolateInProgress,
        Func<TResult> onIsolateComplete,
        Func<TResult> onRestoreInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AssociateInProgress => onAssociateInProgress(),
            _ when this == AssociateComplete => onAssociateComplete(),
            _ when this == AssociateFailed => onAssociateFailed(),
            _ when this == DisassociateInProgress => onDisassociateInProgress(),
            _ when this == DisassociateComplete => onDisassociateComplete(),
            _ when this == DisassociateFailed => onDisassociateFailed(),
            _ when this == IsolateInProgress => onIsolateInProgress(),
            _ when this == IsolateComplete => onIsolateComplete(),
            _ when this == RestoreInProgress => onRestoreInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociateInProgress,
        Action onAssociateComplete,
        Action onAssociateFailed,
        Action onDisassociateInProgress,
        Action onDisassociateComplete,
        Action onDisassociateFailed,
        Action onIsolateInProgress,
        Action onIsolateComplete,
        Action onRestoreInProgress,
        Action<string> otherwise)
    {
        if (this == AssociateInProgress) onAssociateInProgress();
        else if (this == AssociateComplete) onAssociateComplete();
        else if (this == AssociateFailed) onAssociateFailed();
        else if (this == DisassociateInProgress) onDisassociateInProgress();
        else if (this == DisassociateComplete) onDisassociateComplete();
        else if (this == DisassociateFailed) onDisassociateFailed();
        else if (this == IsolateInProgress) onIsolateInProgress();
        else if (this == IsolateComplete) onIsolateComplete();
        else if (this == RestoreInProgress) onRestoreInProgress();
        else otherwise(Value);
    }
}
