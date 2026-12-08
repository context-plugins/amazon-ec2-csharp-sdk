using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the transit gateway route table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateTransitGatewayRouteTable>))]
public sealed class StateTransitGatewayRouteTable : OpenStringEnum<StateTransitGatewayRouteTable>
{
    private StateTransitGatewayRouteTable(string value) : base(value)
    {
    }

    public static readonly StateTransitGatewayRouteTable Pending = new("pending");

    public static readonly StateTransitGatewayRouteTable Available = new("available");

    public static readonly StateTransitGatewayRouteTable Deleting = new("deleting");

    public static readonly StateTransitGatewayRouteTable Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
