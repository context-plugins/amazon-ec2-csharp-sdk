using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Returns disabled if the request succeeds; otherwise, it returns an error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllowedImagesSettingsState>))]
public sealed class AllowedImagesSettingsState : OpenStringEnum<AllowedImagesSettingsState>
{
    private AllowedImagesSettingsState(string value) : base(value)
    {
    }

    public static readonly AllowedImagesSettingsState Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
