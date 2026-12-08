using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the internet registry association. Valid values: pending-activation | pending-enable | create-in-progress | create-failed | enable-in-progress | enable-complete | enable-failed | delete-in-progress | delete-complete | delete-failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi>))]
public sealed class StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi : OpenStringEnum<StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi>
{
    private StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi PendingEnable = new(
        "pending-enable");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi CreateInProgress = new(
        "create-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi CreateFailed = new(
        "create-failed");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi EnableInProgress = new(
        "enable-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi EnableComplete = new(
        "enable-complete");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi EnableFailed = new(
        "enable-failed");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi DisableInProgress = new(
        "disable-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi DisableComplete = new(
        "disable-complete");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi DisableFailed = new(
        "disable-failed");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi DeleteInProgress = new(
        "delete-in-progress");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi DeleteComplete = new(
        "delete-complete");

    public static readonly StateAmazonElasticComputeCloudIpamInternetRegistryAssociationApi DeleteFailed = new(
        "delete-failed");

    public TResult Match<TResult>(Func<TResult> onPendingEnable,
        Func<TResult> onCreateInProgress,
        Func<TResult> onCreateFailed,
        Func<TResult> onEnableInProgress,
        Func<TResult> onEnableComplete,
        Func<TResult> onEnableFailed,
        Func<TResult> onDisableInProgress,
        Func<TResult> onDisableComplete,
        Func<TResult> onDisableFailed,
        Func<TResult> onDeleteInProgress,
        Func<TResult> onDeleteComplete,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingEnable => onPendingEnable(),
            _ when this == CreateInProgress => onCreateInProgress(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == EnableInProgress => onEnableInProgress(),
            _ when this == EnableComplete => onEnableComplete(),
            _ when this == EnableFailed => onEnableFailed(),
            _ when this == DisableInProgress => onDisableInProgress(),
            _ when this == DisableComplete => onDisableComplete(),
            _ when this == DisableFailed => onDisableFailed(),
            _ when this == DeleteInProgress => onDeleteInProgress(),
            _ when this == DeleteComplete => onDeleteComplete(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingEnable,
        Action onCreateInProgress,
        Action onCreateFailed,
        Action onEnableInProgress,
        Action onEnableComplete,
        Action onEnableFailed,
        Action onDisableInProgress,
        Action onDisableComplete,
        Action onDisableFailed,
        Action onDeleteInProgress,
        Action onDeleteComplete,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == PendingEnable) onPendingEnable();
        else if (this == CreateInProgress) onCreateInProgress();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == EnableInProgress) onEnableInProgress();
        else if (this == EnableComplete) onEnableComplete();
        else if (this == EnableFailed) onEnableFailed();
        else if (this == DisableInProgress) onDisableInProgress();
        else if (this == DisableComplete) onDisableComplete();
        else if (this == DisableFailed) onDisableFailed();
        else if (this == DeleteInProgress) onDeleteInProgress();
        else if (this == DeleteComplete) onDeleteComplete();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
