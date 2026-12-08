using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The hypervisor for the instance type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HypervisorAmazonElasticComputeCloudOperationsApi>))]
public sealed class HypervisorAmazonElasticComputeCloudOperationsApi : OpenStringEnum<HypervisorAmazonElasticComputeCloudOperationsApi>
{
    private HypervisorAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly HypervisorAmazonElasticComputeCloudOperationsApi Nitro = new("nitro");

    public static readonly HypervisorAmazonElasticComputeCloudOperationsApi Xen = new("xen");

    public TResult Match<TResult>(Func<TResult> onNitro, Func<TResult> onXen, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Nitro => onNitro(),
            _ when this == Xen => onXen(),
            _ => otherwise(Value)
        };

    public void Match(Action onNitro, Action onXen, Action<string> otherwise)
    {
        if (this == Nitro) onNitro();
        else if (this == Xen) onXen();
        else otherwise(Value);
    }
}
