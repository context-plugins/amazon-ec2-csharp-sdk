using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current status of the route in the routing database. Values are in-rib or in-fib depending on if the routes are in the RIB or the FIB database. The Routing Information Base (RIB) serves as a database that stores all the routing information and network topology data collected by a router or routing system, such as routes learned from BGP peers. The RIB is constantly updated as new routing information is received or existing routes change. This ensures that the route server always has the most current view of the network topology and can make optimal routing decisions. The Forwarding Informa
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RouteStatus>))]
public sealed class RouteStatus : OpenStringEnum<RouteStatus>
{
    private RouteStatus(string value) : base(value)
    {
    }

    public static readonly RouteStatus InRib = new("in-rib");

    public static readonly RouteStatus InFib = new("in-fib");

    public TResult Match<TResult>(Func<TResult> onInRib, Func<TResult> onInFib, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InRib => onInRib(),
            _ when this == InFib => onInFib(),
            _ => otherwise(Value)
        };

    public void Match(Action onInRib, Action onInFib, Action<string> otherwise)
    {
        if (this == InRib) onInRib();
        else if (this == InFib) onInFib();
        else otherwise(Value);
    }
}
