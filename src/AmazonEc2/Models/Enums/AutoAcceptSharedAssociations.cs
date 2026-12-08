using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether to automatically accept cross-account subnet associations that are associated with the transit gateway multicast domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoAcceptSharedAssociations>))]
public sealed class AutoAcceptSharedAssociations : OpenStringEnum<AutoAcceptSharedAssociations>
{
    private AutoAcceptSharedAssociations(string value) : base(value)
    {
    }

    public static readonly AutoAcceptSharedAssociations Enable = new("enable");

    public static readonly AutoAcceptSharedAssociations Disable = new("disable");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
