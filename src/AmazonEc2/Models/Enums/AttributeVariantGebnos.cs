using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The attribute to reset. Currently, only the attribute for permission to create volumes can be reset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeVariantGebnos>))]
public sealed class AttributeVariantGebnos : OpenStringEnum<AttributeVariantGebnos>
{
    private AttributeVariantGebnos(string value) : base(value)
    {
    }

    public static readonly AttributeVariantGebnos ProductCodes = new("productCodes");

    public static readonly AttributeVariantGebnos CreateVolumePermission = new("createVolumePermission");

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
