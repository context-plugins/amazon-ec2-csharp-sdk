using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The snapshot attribute to modify. Only volume creation permissions can be modified.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeVariantVfyixn>))]
public sealed class AttributeVariantVfyixn : OpenStringEnum<AttributeVariantVfyixn>
{
    private AttributeVariantVfyixn(string value) : base(value)
    {
    }

    public static readonly AttributeVariantVfyixn ProductCodes = new("productCodes");

    public static readonly AttributeVariantVfyixn CreateVolumePermission = new("createVolumePermission");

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
