using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The name of the storage tier. You must specify archive.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageTierWithoutStandard>))]
public sealed class StorageTierWithoutStandard : OpenStringEnum<StorageTierWithoutStandard>
{
    private StorageTierWithoutStandard(string value) : base(value)
    {
    }

    public static readonly StorageTierWithoutStandard Archive = new("archive");

    public TResult Match<TResult>(Func<TResult> onArchive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Archive => onArchive(),
            _ => otherwise(Value)
        };

    public void Match(Action onArchive, Action<string> otherwise)
    {
        if (this == Archive) onArchive();
        else otherwise(Value);
    }
}
