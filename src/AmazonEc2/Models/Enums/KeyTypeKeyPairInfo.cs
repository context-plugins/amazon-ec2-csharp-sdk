using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of key pair.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyTypeKeyPairInfo>))]
public sealed class KeyTypeKeyPairInfo : OpenStringEnum<KeyTypeKeyPairInfo>
{
    private KeyTypeKeyPairInfo(string value) : base(value)
    {
    }

    public static readonly KeyTypeKeyPairInfo Rsa = new("rsa");

    public static readonly KeyTypeKeyPairInfo Ed25519 = new("ed25519");

    public TResult Match<TResult>(Func<TResult> onRsa, Func<TResult> onEd25519, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rsa => onRsa(),
            _ when this == Ed25519 => onEd25519(),
            _ => otherwise(Value)
        };

    public void Match(Action onRsa, Action onEd25519, Action<string> otherwise)
    {
        if (this == Rsa) onRsa();
        else if (this == Ed25519) onEd25519();
        else otherwise(Value);
    }
}
