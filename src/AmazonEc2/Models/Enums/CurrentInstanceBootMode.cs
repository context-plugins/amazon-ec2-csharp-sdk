using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The boot mode that is used to boot the instance at launch or start. For more information, see Boot modes in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentInstanceBootMode>))]
public sealed class CurrentInstanceBootMode : OpenStringEnum<CurrentInstanceBootMode>
{
    private CurrentInstanceBootMode(string value) : base(value)
    {
    }

    public static readonly CurrentInstanceBootMode LegacyBios = new("legacy-bios");

    public static readonly CurrentInstanceBootMode Uefi = new("uefi");

    public TResult Match<TResult>(Func<TResult> onLegacyBios, Func<TResult> onUefi, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LegacyBios => onLegacyBios(),
            _ when this == Uefi => onUefi(),
            _ => otherwise(Value)
        };

    public void Match(Action onLegacyBios, Action onUefi, Action<string> otherwise)
    {
        if (this == LegacyBios) onLegacyBios();
        else if (this == Uefi) onUefi();
        else otherwise(Value);
    }
}
