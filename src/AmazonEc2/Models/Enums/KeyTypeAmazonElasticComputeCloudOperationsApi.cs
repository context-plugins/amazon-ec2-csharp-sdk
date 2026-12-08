using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The required public endorsement key type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyTypeAmazonElasticComputeCloudOperationsApi>))]
public sealed class KeyTypeAmazonElasticComputeCloudOperationsApi : OpenStringEnum<KeyTypeAmazonElasticComputeCloudOperationsApi>
{
    private KeyTypeAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly KeyTypeAmazonElasticComputeCloudOperationsApi Rsa2048 = new("rsa-2048");

    public static readonly KeyTypeAmazonElasticComputeCloudOperationsApi EccSecP384 = new("ecc-sec-p384");

    public TResult Match<TResult>(Func<TResult> onRsa2048,
        Func<TResult> onEccSecP384,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rsa2048 => onRsa2048(),
            _ when this == EccSecP384 => onEccSecP384(),
            _ => otherwise(Value)
        };

    public void Match(Action onRsa2048, Action onEccSecP384, Action<string> otherwise)
    {
        if (this == Rsa2048) onRsa2048();
        else if (this == EccSecP384) onEccSecP384();
        else otherwise(Value);
    }
}
