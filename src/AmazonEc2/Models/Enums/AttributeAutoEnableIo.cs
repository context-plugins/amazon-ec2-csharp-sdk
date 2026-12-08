using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The attribute of the volume. This parameter is required.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeAutoEnableIo>))]
public sealed class AttributeAutoEnableIo : OpenStringEnum<AttributeAutoEnableIo>
{
    private AttributeAutoEnableIo(string value) : base(value)
    {
    }

    public static readonly AttributeAutoEnableIo AutoEnableIo = new("autoEnableIO");

    public static readonly AttributeAutoEnableIo ProductCodes = new("productCodes");

    public TResult Match<TResult>(Func<TResult> onAutoEnableIo,
        Func<TResult> onProductCodes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AutoEnableIo => onAutoEnableIo(),
            _ when this == ProductCodes => onProductCodes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutoEnableIo, Action onProductCodes, Action<string> otherwise)
    {
        if (this == AutoEnableIo) onAutoEnableIo();
        else if (this == ProductCodes) onProductCodes();
        else otherwise(Value);
    }
}
