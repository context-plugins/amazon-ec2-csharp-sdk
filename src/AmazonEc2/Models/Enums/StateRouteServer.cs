using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the route server.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateRouteServer>))]
public sealed class StateRouteServer : OpenStringEnum<StateRouteServer>
{
    private StateRouteServer(string value) : base(value)
    {
    }

    public static readonly StateRouteServer Pending = new("pending");

    public static readonly StateRouteServer Available = new("available");

    public static readonly StateRouteServer Modifying = new("modifying");

    public static readonly StateRouteServer Deleting = new("deleting");

    public static readonly StateRouteServer Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onModifying,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Modifying => onModifying(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onModifying,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Modifying) onModifying();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
