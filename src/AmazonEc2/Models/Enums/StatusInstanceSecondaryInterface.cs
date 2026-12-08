using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the secondary interface.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInstanceSecondaryInterface>))]
public sealed class StatusInstanceSecondaryInterface : OpenStringEnum<StatusInstanceSecondaryInterface>
{
    private StatusInstanceSecondaryInterface(string value) : base(value)
    {
    }

    public static readonly StatusInstanceSecondaryInterface Available = new("available");

    public static readonly StatusInstanceSecondaryInterface InUse = new("in-use");

    public TResult Match<TResult>(Func<TResult> onAvailable, Func<TResult> onInUse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == InUse => onInUse(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onInUse, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == InUse) onInUse();
        else otherwise(Value);
    }
}
