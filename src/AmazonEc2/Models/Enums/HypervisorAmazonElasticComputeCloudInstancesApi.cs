using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The hypervisor type of the instance. The value xen is used for both Xen and Nitro hypervisors.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HypervisorAmazonElasticComputeCloudInstancesApi>))]
public sealed class HypervisorAmazonElasticComputeCloudInstancesApi : OpenStringEnum<HypervisorAmazonElasticComputeCloudInstancesApi>
{
    private HypervisorAmazonElasticComputeCloudInstancesApi(string value) : base(value)
    {
    }

    public static readonly HypervisorAmazonElasticComputeCloudInstancesApi Ovm = new("ovm");

    public static readonly HypervisorAmazonElasticComputeCloudInstancesApi Xen = new("xen");

    public TResult Match<TResult>(Func<TResult> onOvm, Func<TResult> onXen, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ovm => onOvm(),
            _ when this == Xen => onXen(),
            _ => otherwise(Value)
        };

    public void Match(Action onOvm, Action onXen, Action<string> otherwise)
    {
        if (this == Ovm) onOvm();
        else if (this == Xen) onXen();
        else otherwise(Value);
    }
}
