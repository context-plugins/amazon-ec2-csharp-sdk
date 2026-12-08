using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The container format used to combine disk images with metadata (such as OVF). If absent, only the disk image is exported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContainerFormat>))]
public sealed class ContainerFormat : OpenStringEnum<ContainerFormat>
{
    private ContainerFormat(string value) : base(value)
    {
    }

    public static readonly ContainerFormat Ova = new("ova");

    public TResult Match<TResult>(Func<TResult> onOva, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ova => onOva(),
            _ => otherwise(Value)
        };

    public void Match(Action onOva, Action<string> otherwise)
    {
        if (this == Ova) onOva();
        else otherwise(Value);
    }
}
