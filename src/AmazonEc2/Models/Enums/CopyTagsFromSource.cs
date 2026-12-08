using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Copies the tags from the specified volume to corresponding snapshot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CopyTagsFromSource>))]
public sealed class CopyTagsFromSource : OpenStringEnum<CopyTagsFromSource>
{
    private CopyTagsFromSource(string value) : base(value)
    {
    }

    public static readonly CopyTagsFromSource Volume = new("volume");

    public TResult Match<TResult>(Func<TResult> onVolume, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Volume => onVolume(),
            _ => otherwise(Value)
        };

    public void Match(Action onVolume, Action<string> otherwise)
    {
        if (this == Volume) onVolume();
        else otherwise(Value);
    }
}
