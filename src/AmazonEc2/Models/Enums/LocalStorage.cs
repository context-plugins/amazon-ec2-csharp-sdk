using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether instance types with instance store volumes are included, excluded, or required. For more information, Amazon EC2 instance store in the Amazon EC2 User Guide. To include instance types with instance store volumes, specify included. To require only instance types with instance store volumes, specify required. To exclude instance types with instance store volumes, specify excluded. Default: included
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LocalStorage>))]
public sealed class LocalStorage : OpenStringEnum<LocalStorage>
{
    private LocalStorage(string value) : base(value)
    {
    }

    public static readonly LocalStorage Included = new("included");

    public static readonly LocalStorage Required = new("required");

    public static readonly LocalStorage Excluded = new("excluded");

    public TResult Match<TResult>(Func<TResult> onIncluded,
        Func<TResult> onRequired,
        Func<TResult> onExcluded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Included => onIncluded(),
            _ when this == Required => onRequired(),
            _ when this == Excluded => onExcluded(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncluded, Action onRequired, Action onExcluded, Action<string> otherwise)
    {
        if (this == Included) onIncluded();
        else if (this == Required) onRequired();
        else if (this == Excluded) onExcluded();
        else otherwise(Value);
    }
}
