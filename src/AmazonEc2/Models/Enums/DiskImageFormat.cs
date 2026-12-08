using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The disk image format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DiskImageFormat>))]
public sealed class DiskImageFormat : OpenStringEnum<DiskImageFormat>
{
    private DiskImageFormat(string value) : base(value)
    {
    }

    public static readonly DiskImageFormat Vmdk = new("VMDK");

    public static readonly DiskImageFormat Raw = new("RAW");

    public static readonly DiskImageFormat Vhd = new("VHD");

    public TResult Match<TResult>(Func<TResult> onVmdk,
        Func<TResult> onRaw,
        Func<TResult> onVhd,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vmdk => onVmdk(),
            _ when this == Raw => onRaw(),
            _ when this == Vhd => onVhd(),
            _ => otherwise(Value)
        };

    public void Match(Action onVmdk, Action onRaw, Action onVhd, Action<string> otherwise)
    {
        if (this == Vmdk) onVmdk();
        else if (this == Raw) onRaw();
        else if (this == Vhd) onVhd();
        else otherwise(Value);
    }
}
