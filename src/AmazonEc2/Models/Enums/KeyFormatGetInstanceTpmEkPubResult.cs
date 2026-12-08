using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The public endorsement key format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyFormatGetInstanceTpmEkPubResult>))]
public sealed class KeyFormatGetInstanceTpmEkPubResult : OpenStringEnum<KeyFormatGetInstanceTpmEkPubResult>
{
    private KeyFormatGetInstanceTpmEkPubResult(string value) : base(value)
    {
    }

    public static readonly KeyFormatGetInstanceTpmEkPubResult Der = new("der");

    public static readonly KeyFormatGetInstanceTpmEkPubResult Tpmt = new("tpmt");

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
