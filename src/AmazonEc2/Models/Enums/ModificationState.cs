using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current modification state of the appliance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModificationState>))]
public sealed class ModificationState : OpenStringEnum<ModificationState>
{
    private ModificationState(string value) : base(value)
    {
    }

    public static readonly ModificationState Modifying = new("modifying");

    public static readonly ModificationState Completed = new("completed");

    public static readonly ModificationState Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onModifying,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Modifying => onModifying(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onModifying, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Modifying) onModifying();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
