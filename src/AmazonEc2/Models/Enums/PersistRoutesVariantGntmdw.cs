using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether to persist routes after all BGP sessions are terminated. enable: Routes will be persisted in FIB and RIB after all BGP sessions are terminated. disable: Routes will not be persisted in FIB and RIB after all BGP sessions are terminated. reset: If a route server has persisted routes due to all BGP sessions having ended, reset will withdraw all routes and reset route server to an empty FIB and RIB.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PersistRoutesVariantGntmdw>))]
public sealed class PersistRoutesVariantGntmdw : OpenStringEnum<PersistRoutesVariantGntmdw>
{
    private PersistRoutesVariantGntmdw(string value) : base(value)
    {
    }

    public static readonly PersistRoutesVariantGntmdw Enable = new("enable");

    public static readonly PersistRoutesVariantGntmdw Disable = new("disable");

    public static readonly PersistRoutesVariantGntmdw Reset = new("reset");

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
