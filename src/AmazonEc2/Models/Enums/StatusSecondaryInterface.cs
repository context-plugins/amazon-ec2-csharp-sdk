using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the secondary interface.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSecondaryInterface>))]
public sealed class StatusSecondaryInterface : OpenStringEnum<StatusSecondaryInterface>
{
    private StatusSecondaryInterface(string value) : base(value)
    {
    }

    public static readonly StatusSecondaryInterface Available = new("available");

    public static readonly StatusSecondaryInterface InUse = new("in-use");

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
