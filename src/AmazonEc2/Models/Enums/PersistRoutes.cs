using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether routes should be persisted after all BGP sessions are terminated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PersistRoutes>))]
public sealed class PersistRoutes : OpenStringEnum<PersistRoutes>
{
    private PersistRoutes(string value) : base(value)
    {
    }

    public static readonly PersistRoutes Enable = new("enable");

    public static readonly PersistRoutes Disable = new("disable");

    public static readonly PersistRoutes Reset = new("reset");

    public TResult Match<TResult>(Func<TResult> onEnable,
        Func<TResult> onDisable,
        Func<TResult> onReset,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ when this == Reset => onReset(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action onReset, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else if (this == Reset) onReset();
        else otherwise(Value);
    }
}
