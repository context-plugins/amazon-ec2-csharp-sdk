using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether to exclude Elastic File System traffic from encryption enforcement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ElasticFileSystemExclusion>))]
public sealed class ElasticFileSystemExclusion : OpenStringEnum<ElasticFileSystemExclusion>
{
    private ElasticFileSystemExclusion(string value) : base(value)
    {
    }

    public static readonly ElasticFileSystemExclusion Enable = new("enable");

    public static readonly ElasticFileSystemExclusion Disable = new("disable");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
