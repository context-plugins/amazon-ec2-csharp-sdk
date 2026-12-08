using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Only supported for instances in Local Zones and for instances on Outposts that support local snapshots. If the source instance is not in one of these locations, omit this parameter. The Amazon S3 location where the snapshots will be stored. To create local snapshots in the same Local Zone or on the same Outpost as the source instance, specify local. To create regional snapshots in the parent Region of the Local Zone or Outpost, specify regional. If the source instance is in a Local Zone and you omit this parameter, regional snapshots are created in the parent Region of the Local Zone. If the s
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SnapshotLocation>))]
public sealed class SnapshotLocation : OpenStringEnum<SnapshotLocation>
{
    private SnapshotLocation(string value) : base(value)
    {
    }

    public static readonly SnapshotLocation Regional = new("regional");

    public static readonly SnapshotLocation Local = new("local");

    public TResult Match<TResult>(Func<TResult> onRegional, Func<TResult> onLocal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Regional => onRegional(),
            _ when this == Local => onLocal(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegional, Action onLocal, Action<string> otherwise)
    {
        if (this == Regional) onRegional();
        else if (this == Local) onLocal();
        else otherwise(Value);
    }
}
