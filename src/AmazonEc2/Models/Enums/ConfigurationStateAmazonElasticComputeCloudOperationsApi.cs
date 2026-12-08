using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the service link virtual interface.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationStateAmazonElasticComputeCloudOperationsApi>))]
public sealed class ConfigurationStateAmazonElasticComputeCloudOperationsApi : OpenStringEnum<ConfigurationStateAmazonElasticComputeCloudOperationsApi>
{
    private ConfigurationStateAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly ConfigurationStateAmazonElasticComputeCloudOperationsApi Pending = new("pending");

    public static readonly ConfigurationStateAmazonElasticComputeCloudOperationsApi Available = new("available");

    public static readonly ConfigurationStateAmazonElasticComputeCloudOperationsApi Deleting = new("deleting");

    public static readonly ConfigurationStateAmazonElasticComputeCloudOperationsApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
