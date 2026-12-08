using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of the secondary network.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonElasticComputeCloudSecondaryNetworkApi>))]
public sealed class TypeAmazonElasticComputeCloudSecondaryNetworkApi : OpenStringEnum<TypeAmazonElasticComputeCloudSecondaryNetworkApi>
{
    private TypeAmazonElasticComputeCloudSecondaryNetworkApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonElasticComputeCloudSecondaryNetworkApi Rdma = new("rdma");

    public TResult Match<TResult>(Func<TResult> onRdma, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rdma => onRdma(),
            _ => otherwise(Value)
        };

    public void Match(Action onRdma, Action<string> otherwise)
    {
        if (this == Rdma) onRdma();
        else otherwise(Value);
    }
}
