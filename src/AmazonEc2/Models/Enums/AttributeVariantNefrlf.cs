using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The name of the attribute.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeVariantNefrlf>))]
public sealed class AttributeVariantNefrlf : OpenStringEnum<AttributeVariantNefrlf>
{
    private AttributeVariantNefrlf(string value) : base(value)
    {
    }

    public static readonly AttributeVariantNefrlf Description = new("description");

    public static readonly AttributeVariantNefrlf Name = new("name");

    public static readonly AttributeVariantNefrlf LoadPermission = new("loadPermission");

    public static readonly AttributeVariantNefrlf ProductCodes = new("productCodes");

    public TResult Match<TResult>(Func<TResult> onDescription,
        Func<TResult> onName,
        Func<TResult> onLoadPermission,
        Func<TResult> onProductCodes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Description => onDescription(),
            _ when this == Name => onName(),
            _ when this == LoadPermission => onLoadPermission(),
            _ when this == ProductCodes => onProductCodes(),
            _ => otherwise(Value)
        };

    public void Match(Action onDescription,
        Action onName,
        Action onLoadPermission,
        Action onProductCodes,
        Action<string> otherwise)
    {
        if (this == Description) onDescription();
        else if (this == Name) onName();
        else if (this == LoadPermission) onLoadPermission();
        else if (this == ProductCodes) onProductCodes();
        else otherwise(Value);
    }
}
