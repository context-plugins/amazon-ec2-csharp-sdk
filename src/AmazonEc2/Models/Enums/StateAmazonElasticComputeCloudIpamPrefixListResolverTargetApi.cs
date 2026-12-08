using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the IPAM prefix list resolver target. Valid values include create-in-progress, create-complete, create-failed, modify-in-progress, modify-complete, modify-failed, delete-in-progress, delete-complete, and delete-failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi>))]
public sealed class StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi : OpenStringEnum<StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi>
{
    private StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi CreateInProgress = new(
        "create-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi CreateComplete = new(
        "create-complete");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi CreateFailed = new(
        "create-failed");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi ModifyInProgress = new(
        "modify-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi ModifyComplete = new(
        "modify-complete");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi ModifyFailed = new(
        "modify-failed");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi SyncInProgress = new(
        "sync-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi SyncComplete = new(
        "sync-complete");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi SyncFailed = new(
        "sync-failed");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi DeleteInProgress = new(
        "delete-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi DeleteComplete = new(
        "delete-complete");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi DeleteFailed = new(
        "delete-failed");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi IsolateInProgress = new(
        "isolate-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi IsolateComplete = new(
        "isolate-complete");

    public static readonly StateAmazonElasticComputeCloudIpamPrefixListResolverTargetApi RestoreInProgress = new(
        "restore-in-progress");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onModifyInProgress,
        Func<TResult> onModifyComplete,
        Func<TResult> onModifyFailed,
        Func<TResult> onSyncInProgress,
        Func<TResult> onSyncComplete,
        Func<TResult> onSyncFailed,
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
            _ when this == SyncInProgress => onSyncInProgress(),
            _ when this == SyncComplete => onSyncComplete(),
            _ when this == SyncFailed => onSyncFailed(),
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
        Action onSyncInProgress,
        Action onSyncComplete,
        Action onSyncFailed,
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
        else if (this == SyncInProgress) onSyncInProgress();
        else if (this == SyncComplete) onSyncComplete();
        else if (this == SyncFailed) onSyncFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == IsolateInProgress) onIsolateInProgress();
        else if (this == IsolateComplete) onIsolateComplete();
        else if (this == RestoreInProgress) onRestoreInProgress();
        else otherwise(Value);
    }
}
