using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The lifecycle state of the resource discovery. create-in-progress - Resource discovery is being created. create-complete - Resource discovery creation is complete. create-failed - Resource discovery creation has failed. modify-in-progress - Resource discovery is being modified. modify-complete - Resource discovery modification is complete. modify-failed - Resource discovery modification has failed. delete-in-progress - Resource discovery is being deleted. delete-complete - Resource discovery deletion is complete. delete-failed - Resource discovery deletion has failed. isolate-in-progress - Ama
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateIpamResourceDiscovery>))]
public sealed class StateIpamResourceDiscovery : OpenStringEnum<StateIpamResourceDiscovery>
{
    private StateIpamResourceDiscovery(string value) : base(value)
    {
    }

    public static readonly StateIpamResourceDiscovery CreateInProgress = new("create-in-progress");

    public static readonly StateIpamResourceDiscovery CreateComplete = new("create-complete");

    public static readonly StateIpamResourceDiscovery CreateFailed = new("create-failed");

    public static readonly StateIpamResourceDiscovery ModifyInProgress = new("modify-in-progress");

    public static readonly StateIpamResourceDiscovery ModifyComplete = new("modify-complete");

    public static readonly StateIpamResourceDiscovery ModifyFailed = new("modify-failed");

    public static readonly StateIpamResourceDiscovery DeleteInProgress = new("delete-in-progress");

    public static readonly StateIpamResourceDiscovery DeleteComplete = new("delete-complete");

    public static readonly StateIpamResourceDiscovery DeleteFailed = new("delete-failed");

    public static readonly StateIpamResourceDiscovery IsolateInProgress = new("isolate-in-progress");

    public static readonly StateIpamResourceDiscovery IsolateComplete = new("isolate-complete");

    public static readonly StateIpamResourceDiscovery RestoreInProgress = new("restore-in-progress");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onModifyInProgress,
        Func<TResult> onModifyComplete,
        Func<TResult> onModifyFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDeleteFailed,
        Func<TResult> onIsolateInProgress,
        Func<TResult> onIsolateComplete,
        Func<TResult> onRestoreInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == ModifyInProgress => onModifyInProgress(),
            _ when this == ModifyComplete => onModifyComplete(),
            _ when this == ModifyFailed => onModifyFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == IsolateInProgress => onIsolateInProgress(),
            _ when this == IsolateComplete => onIsolateComplete(),
            _ when this == RestoreInProgress => onRestoreInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateComplete,
        Action onCreateFailed,
        Action onModifyInProgress,
        Action onModifyComplete,
        Action onModifyFailed,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action onDeleteFailed,
        Action onIsolateInProgress,
        Action onIsolateComplete,
        Action onRestoreInProgress,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == ModifyInProgress) onModifyInProgress();
        else if (this == ModifyComplete) onModifyComplete();
        else if (this == ModifyFailed) onModifyFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == IsolateInProgress) onIsolateInProgress();
        else if (this == IsolateComplete) onIsolateComplete();
        else if (this == RestoreInProgress) onRestoreInProgress();
        else otherwise(Value);
    }
}
