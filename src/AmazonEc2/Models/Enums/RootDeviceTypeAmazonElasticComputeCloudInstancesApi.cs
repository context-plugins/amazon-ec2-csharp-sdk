using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The root device type used by the AMI. The AMI can use an EBS volume or an instance store volume.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RootDeviceTypeAmazonElasticComputeCloudInstancesApi>))]
public sealed class RootDeviceTypeAmazonElasticComputeCloudInstancesApi : OpenStringEnum<RootDeviceTypeAmazonElasticComputeCloudInstancesApi>
{
    private RootDeviceTypeAmazonElasticComputeCloudInstancesApi(string value) : base(value)
    {
    }

    public static readonly RootDeviceTypeAmazonElasticComputeCloudInstancesApi Ebs = new("ebs");

    public static readonly RootDeviceTypeAmazonElasticComputeCloudInstancesApi InstanceStore = new("instance-store");

    public TResult Match<TResult>(Func<TResult> onEbs,
        Func<TResult> onInstanceStore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ebs => onEbs(),
            _ when this == InstanceStore => onInstanceStore(),
            _ => otherwise(Value)
        };

    public void Match(Action onEbs, Action onInstanceStore, Action<string> otherwise)
    {
        if (this == Ebs) onEbs();
        else if (this == InstanceStore) onInstanceStore();
        else otherwise(Value);
    }
}
