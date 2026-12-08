using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The boot mode of the new image, which overrides the default boot mode. By default, if you do not specify this parameter, the new image inherits the boot-mode from the source instance. A value of uefi indicates that the image only supports UEFI boot mode. You can specify this parameter only if the current-instance-boot-mode of the source instance is uefi. To find the boot-mode or current-instance-boot-mode of an instance, see DescribeInstances. The operating system contained in the AMI must be configured to support the specified boot mode. For more information, see Instance launch behavior with
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BootModeOverride>))]
public sealed class BootModeOverride : OpenStringEnum<BootModeOverride>
{
    private BootModeOverride(string value) : base(value)
    {
    }

    public static readonly BootModeOverride Uefi = new("uefi");

    public TResult Match<TResult>(Func<TResult> onUefi, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Uefi => onUefi(),
            _ => otherwise(Value)
        };

    public void Match(Action onUefi, Action<string> otherwise)
    {
        if (this == Uefi) onUefi();
        else otherwise(Value);
    }
}
