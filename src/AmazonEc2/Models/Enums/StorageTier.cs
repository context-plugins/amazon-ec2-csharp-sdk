using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The storage tier in which the snapshot is stored. standard indicates that the snapshot is stored in the standard snapshot storage tier and that it is ready for use. archive indicates that the snapshot is currently archived and that it must be restored before it can be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageTier>))]
public sealed class StorageTier : OpenStringEnum<StorageTier>
{
    private StorageTier(string value) : base(value)
    {
    }

    public static readonly StorageTier Archive = new("archive");

    public static readonly StorageTier Standard = new("standard");

    public TResult Match<TResult>(Func<TResult> onArchive, Func<TResult> onStandard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Archive => onArchive(),
            _ when this == Standard => onStandard(),
            _ => otherwise(Value)
        };

    public void Match(Action onArchive, Action onStandard, Action<string> otherwise)
    {
        if (this == Archive) onArchive();
        else if (this == Standard) onStandard();
        else otherwise(Value);
    }
}
