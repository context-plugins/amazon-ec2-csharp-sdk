using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of product code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProductCodeType>))]
public sealed class ProductCodeType : OpenStringEnum<ProductCodeType>
{
    private ProductCodeType(string value) : base(value)
    {
    }

    public static readonly ProductCodeType Devpay = new("devpay");

    public static readonly ProductCodeType Marketplace = new("marketplace");

    public TResult Match<TResult>(Func<TResult> onDevpay,
        Func<TResult> onMarketplace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Devpay => onDevpay(),
            _ when this == Marketplace => onMarketplace(),
            _ => otherwise(Value)
        };

    public void Match(Action onDevpay, Action onMarketplace, Action<string> otherwise)
    {
        if (this == Devpay) onDevpay();
        else if (this == Marketplace) onMarketplace();
        else otherwise(Value);
    }
}
