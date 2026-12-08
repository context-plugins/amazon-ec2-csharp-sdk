using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether data is encrypted at rest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionSupport>))]
public sealed class EncryptionSupport : OpenStringEnum<EncryptionSupport>
{
    private EncryptionSupport(string value) : base(value)
    {
    }

    public static readonly EncryptionSupport Unsupported = new("unsupported");

    public static readonly EncryptionSupport Required = new("required");

    public TResult Match<TResult>(Func<TResult> onUnsupported,
        Func<TResult> onRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unsupported => onUnsupported(),
            _ when this == Required => onRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnsupported, Action onRequired, Action<string> otherwise)
    {
        if (this == Unsupported) onUnsupported();
        else if (this == Required) onRequired();
        else otherwise(Value);
    }
}
