using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The format of the key pair. Default: pem
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyFormat>))]
public sealed class KeyFormat : OpenStringEnum<KeyFormat>
{
    private KeyFormat(string value) : base(value)
    {
    }

    public static readonly KeyFormat Pem = new("pem");

    public static readonly KeyFormat Ppk = new("ppk");

    public TResult Match<TResult>(Func<TResult> onPem, Func<TResult> onPpk, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pem => onPem(),
            _ when this == Ppk => onPpk(),
            _ => otherwise(Value)
        };

    public void Match(Action onPem, Action onPpk, Action<string> otherwise)
    {
        if (this == Pem) onPem();
        else if (this == Ppk) onPpk();
        else otherwise(Value);
    }
}
