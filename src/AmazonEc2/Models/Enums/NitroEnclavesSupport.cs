using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether Nitro Enclaves is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NitroEnclavesSupport>))]
public sealed class NitroEnclavesSupport : OpenStringEnum<NitroEnclavesSupport>
{
    private NitroEnclavesSupport(string value) : base(value)
    {
    }

    public static readonly NitroEnclavesSupport Unsupported = new("unsupported");

    public static readonly NitroEnclavesSupport Supported = new("supported");

    public TResult Match<TResult>(Func<TResult> onUnsupported,
        Func<TResult> onSupported,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unsupported => onUnsupported(),
            _ when this == Supported => onSupported(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnsupported, Action onSupported, Action<string> otherwise)
    {
        if (this == Unsupported) onUnsupported();
        else if (this == Supported) onSupported();
        else otherwise(Value);
    }
}
