using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of image.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImageType>))]
public sealed class ImageType : OpenStringEnum<ImageType>
{
    private ImageType(string value) : base(value)
    {
    }

    public static readonly ImageType Machine = new("machine");

    public static readonly ImageType Kernel = new("kernel");

    public static readonly ImageType Ramdisk = new("ramdisk");

    public TResult Match<TResult>(Func<TResult> onMachine,
        Func<TResult> onKernel,
        Func<TResult> onRamdisk,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Machine => onMachine(),
            _ when this == Kernel => onKernel(),
            _ when this == Ramdisk => onRamdisk(),
            _ => otherwise(Value)
        };

    public void Match(Action onMachine, Action onKernel, Action onRamdisk, Action<string> otherwise)
    {
        if (this == Machine) onMachine();
        else if (this == Kernel) onKernel();
        else if (this == Ramdisk) onRamdisk();
        else otherwise(Value);
    }
}
