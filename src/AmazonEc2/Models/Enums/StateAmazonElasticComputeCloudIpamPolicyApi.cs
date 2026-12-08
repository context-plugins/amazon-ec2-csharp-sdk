using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the IPAM policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudIpamPolicyApi>))]
public sealed class StateAmazonElasticComputeCloudIpamPolicyApi : OpenStringEnum<StateAmazonElasticComputeCloudIpamPolicyApi>
{
    private StateAmazonElasticComputeCloudIpamPolicyApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi CreateInProgress = new("create-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi CreateComplete = new("create-complete");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi CreateFailed = new("create-failed");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi ModifyInProgress = new("modify-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi ModifyComplete = new("modify-complete");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi ModifyFailed = new("modify-failed");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi DeleteInProgress = new("delete-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi DeleteComplete = new("delete-complete");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi DeleteFailed = new("delete-failed");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi IsolateInProgress = new("isolate-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi IsolateComplete = new("isolate-complete");

    public static readonly StateAmazonElasticComputeCloudIpamPolicyApi RestoreInProgress = new("restore-in-progress");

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
