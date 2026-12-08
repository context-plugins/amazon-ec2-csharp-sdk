using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The snapshot attribute you would like to view.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeAmazonElasticComputeCloudSnapshotAttributeApi>))]
public sealed class AttributeAmazonElasticComputeCloudSnapshotAttributeApi : OpenStringEnum<AttributeAmazonElasticComputeCloudSnapshotAttributeApi>
{
    private AttributeAmazonElasticComputeCloudSnapshotAttributeApi(string value) : base(value)
    {
    }

    public static readonly AttributeAmazonElasticComputeCloudSnapshotAttributeApi ProductCodes = new("productCodes");

    public static readonly AttributeAmazonElasticComputeCloudSnapshotAttributeApi CreateVolumePermission = new(
        "createVolumePermission");

    public TResult Match<TResult>(Func<TResult> onProductCodes,
        Func<TResult> onCreateVolumePermission,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProductCodes => onProductCodes(),
            _ when this == CreateVolumePermission => onCreateVolumePermission(),
            _ => otherwise(Value)
        };

    public void Match(Action onProductCodes, Action onCreateVolumePermission, Action<string> otherwise)
    {
        if (this == ProductCodes) onProductCodes();
        else if (this == CreateVolumePermission) onCreateVolumePermission();
        else otherwise(Value);
    }
}
