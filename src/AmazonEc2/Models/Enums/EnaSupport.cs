using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether Elastic Network Adapter (ENA) is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnaSupport>))]
public sealed class EnaSupport : OpenStringEnum<EnaSupport>
{
    private EnaSupport(string value) : base(value)
    {
    }

    public static readonly EnaSupport Unsupported = new("unsupported");

    public static readonly EnaSupport Supported = new("supported");

    public static readonly EnaSupport Required = new("required");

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
