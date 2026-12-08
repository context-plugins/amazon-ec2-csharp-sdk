using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the exclusion.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi>))]
public sealed class StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi : OpenStringEnum<StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi>
{
    private StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi CreateInProgress = new(
        "create-in-progress");

    public static readonly StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi CreateComplete = new(
        "create-complete");

    public static readonly StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi CreateFailed = new(
        "create-failed");

    public static readonly StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi UpdateInProgress = new(
        "update-in-progress");

    public static readonly StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi UpdateComplete = new(
        "update-complete");

    public static readonly StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi UpdateFailed = new(
        "update-failed");

    public static readonly StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi DeleteInProgress = new(
        "delete-in-progress");

    public static readonly StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi DeleteComplete = new(
        "delete-complete");

    public static readonly StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi DisableInProgress = new(
        "disable-in-progress");

    public static readonly StateAmazonElasticComputeCloudVpcBlockPublicAccessExclusionApi DisableComplete = new(
        "disable-complete");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateComplete,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDisableInProgress,
        Func<TResult> onDisableComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateComplete => onUpdateComplete(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DisableInProgress => onDisableInProgress(),
            _ when this == DisableComplete => onDisableComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateComplete,
        Action onCreateFailed,
        Action onUpdateInProgress,
        Action onUpdateComplete,
        Action onUpdateFailed,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action onDisableInProgress,
        Action onDisableComplete,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateComplete) onUpdateComplete();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DisableInProgress) onDisableInProgress();
        else if (this == DisableComplete) onDisableComplete();
        else otherwise(Value);
    }
}
