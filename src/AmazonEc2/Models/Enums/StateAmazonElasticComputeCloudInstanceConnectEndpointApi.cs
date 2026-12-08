using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the EC2 Instance Connect Endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudInstanceConnectEndpointApi>))]
public sealed class StateAmazonElasticComputeCloudInstanceConnectEndpointApi : OpenStringEnum<StateAmazonElasticComputeCloudInstanceConnectEndpointApi>
{
    private StateAmazonElasticComputeCloudInstanceConnectEndpointApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudInstanceConnectEndpointApi CreateInProgress = new(
        "create-in-progress");

    public static readonly StateAmazonElasticComputeCloudInstanceConnectEndpointApi CreateComplete = new(
        "create-complete");

    public static readonly StateAmazonElasticComputeCloudInstanceConnectEndpointApi CreateFailed = new("create-failed");

    public static readonly StateAmazonElasticComputeCloudInstanceConnectEndpointApi DeleteInProgress = new(
        "delete-in-progress");

    public static readonly StateAmazonElasticComputeCloudInstanceConnectEndpointApi DeleteComplete = new(
        "delete-complete");

    public static readonly StateAmazonElasticComputeCloudInstanceConnectEndpointApi DeleteFailed = new("delete-failed");

    public static readonly StateAmazonElasticComputeCloudInstanceConnectEndpointApi UpdateInProgress = new(
        "update-in-progress");

    public static readonly StateAmazonElasticComputeCloudInstanceConnectEndpointApi UpdateComplete = new(
        "update-complete");

    public static readonly StateAmazonElasticComputeCloudInstanceConnectEndpointApi UpdateFailed = new("update-failed");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDeleteFailed,
        Func<TResult> onUpdateInProgress,
        Func<TResult> onUpdateComplete,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ when this == UpdateComplete => onUpdateComplete(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateComplete,
        Action onCreateFailed,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action onDeleteFailed,
        Action onUpdateInProgress,
        Action onUpdateComplete,
        Action onUpdateFailed,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteFailed) onDeleteFailed();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else if (this == UpdateComplete) onUpdateComplete();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
