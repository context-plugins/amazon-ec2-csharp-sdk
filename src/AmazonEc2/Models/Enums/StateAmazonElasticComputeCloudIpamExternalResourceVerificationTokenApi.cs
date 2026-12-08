using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Token state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi>))]
public sealed class StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi : OpenStringEnum<StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi>
{
    private StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi CreateInProgress = new(
        "create-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi CreateComplete = new(
        "create-complete");

    public static readonly StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi CreateFailed = new(
        "create-failed");

    public static readonly StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi DeleteInProgress = new(
        "delete-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi DeleteComplete = new(
        "delete-complete");

    public static readonly StateAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi DeleteFailed = new(
        "delete-failed");

    public TResult Match<TResult>(Func<TResult> onCreateInProgress,
        Func<TResult> onCreateComplete,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateComplete => onCreateComplete(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateInProgress,
        Action onCreateComplete,
        Action onCreateFailed,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateComplete) onCreateComplete();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
