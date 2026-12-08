using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the local gateway virtual interface group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfigurationStateAmazonElasticComputeCloudLocalGatewayVirtualInterfaceGroupApi>))]
public sealed class ConfigurationStateAmazonElasticComputeCloudLocalGatewayVirtualInterfaceGroupApi : OpenStringEnum<ConfigurationStateAmazonElasticComputeCloudLocalGatewayVirtualInterfaceGroupApi>
{
    private ConfigurationStateAmazonElasticComputeCloudLocalGatewayVirtualInterfaceGroupApi(string value) : base(value)
    {
    }

    public static readonly ConfigurationStateAmazonElasticComputeCloudLocalGatewayVirtualInterfaceGroupApi Pending = new(
        "pending");

    public static readonly ConfigurationStateAmazonElasticComputeCloudLocalGatewayVirtualInterfaceGroupApi Incomplete = new(
        "incomplete");

    public static readonly ConfigurationStateAmazonElasticComputeCloudLocalGatewayVirtualInterfaceGroupApi Available = new(
        "available");

    public static readonly ConfigurationStateAmazonElasticComputeCloudLocalGatewayVirtualInterfaceGroupApi Deleting = new(
        "deleting");

    public static readonly ConfigurationStateAmazonElasticComputeCloudLocalGatewayVirtualInterfaceGroupApi Deleted = new(
        "deleted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onIncomplete,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Incomplete => onIncomplete(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onIncomplete,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Incomplete) onIncomplete();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
