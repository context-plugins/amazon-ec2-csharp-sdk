using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedBootMode>))]
public sealed class SupportedBootMode : OpenStringEnum<SupportedBootMode>
{
    private SupportedBootMode(string value) : base(value)
    {
    }

    public static readonly SupportedBootMode LegacyBios = new("legacy-bios");

    public static readonly SupportedBootMode Uefi = new("uefi");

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
