using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of key pair. Note that ED25519 keys are not supported for Windows instances. Default: rsa
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyType>))]
public sealed class KeyType : OpenStringEnum<KeyType>
{
    private KeyType(string value) : base(value)
    {
    }

    public static readonly KeyType Rsa = new("rsa");

    public static readonly KeyType Ed25519 = new("ed25519");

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
