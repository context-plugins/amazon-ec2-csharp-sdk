using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The required public endorsement key format. Specify der for a DER-encoded public key that is compatible with OpenSSL. Specify tpmt for a TPM 2.0 format that is compatible with tpm2-tools. The returned key is base64 encoded.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyFormatAmazonElasticComputeCloudOperationsApi>))]
public sealed class KeyFormatAmazonElasticComputeCloudOperationsApi : OpenStringEnum<KeyFormatAmazonElasticComputeCloudOperationsApi>
{
    private KeyFormatAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly KeyFormatAmazonElasticComputeCloudOperationsApi Der = new("der");

    public static readonly KeyFormatAmazonElasticComputeCloudOperationsApi Tpmt = new("tpmt");

    public TResult Match<TResult>(Func<TResult> onDer, Func<TResult> onTpmt, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Der => onDer(),
            _ when this == Tpmt => onTpmt(),
            _ => otherwise(Value)
        };

    public void Match(Action onDer, Action onTpmt, Action<string> otherwise)
    {
        if (this == Der) onDer();
        else if (this == Tpmt) onTpmt();
        else otherwise(Value);
    }
}
