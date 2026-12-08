using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether non-volatile memory express (NVMe) is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NvmeSupport>))]
public sealed class NvmeSupport : OpenStringEnum<NvmeSupport>
{
    private NvmeSupport(string value) : base(value)
    {
    }

    public static readonly NvmeSupport Unsupported = new("unsupported");

    public static readonly NvmeSupport Supported = new("supported");

    public static readonly NvmeSupport Required = new("required");

    public TResult Match<TResult>(Func<TResult> onUnsupported,
        Func<TResult> onSupported,
        Func<TResult> onRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unsupported => onUnsupported(),
            _ when this == Supported => onSupported(),
            _ when this == Required => onRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnsupported, Action onSupported, Action onRequired, Action<string> otherwise)
    {
        if (this == Unsupported) onUnsupported();
        else if (this == Supported) onSupported();
        else if (this == Required) onRequired();
        else otherwise(Value);
    }
}
