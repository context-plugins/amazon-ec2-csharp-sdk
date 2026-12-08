using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether the instance type is Amazon EBS-optimized. For more information, see Amazon EBS-optimized instances in Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EbsOptimizedSupport>))]
public sealed class EbsOptimizedSupport : OpenStringEnum<EbsOptimizedSupport>
{
    private EbsOptimizedSupport(string value) : base(value)
    {
    }

    public static readonly EbsOptimizedSupport Unsupported = new("unsupported");

    public static readonly EbsOptimizedSupport Supported = new("supported");

    public static readonly EbsOptimizedSupport Default = new("default");

    public TResult Match<TResult>(Func<TResult> onUnsupported,
        Func<TResult> onSupported,
        Func<TResult> onDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unsupported => onUnsupported(),
            _ when this == Supported => onSupported(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnsupported, Action onSupported, Action onDefault, Action<string> otherwise)
    {
        if (this == Unsupported) onUnsupported();
        else if (this == Supported) onSupported();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
