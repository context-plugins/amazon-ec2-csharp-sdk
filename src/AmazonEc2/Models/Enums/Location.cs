using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Only supported for volumes in Local Zones. If the source volume is not in a Local Zone, omit this parameter. To create a local snapshot in the same Local Zone as the source volume, specify local. To create a regional snapshot in the parent Region of the Local Zone, specify regional or omit this parameter. Default value: regional
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Location>))]
public sealed class Location : OpenStringEnum<Location>
{
    private Location(string value) : base(value)
    {
    }

    public static readonly Location Regional = new("regional");

    public static readonly Location Local = new("local");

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
