using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the route. The blackhole state indicates that the route's target isn't available (for example, the specified gateway isn't attached to the VPC, or the specified NAT instance has been terminated).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateRoute>))]
public sealed class StateRoute : OpenStringEnum<StateRoute>
{
    private StateRoute(string value) : base(value)
    {
    }

    public static readonly StateRoute Active = new("active");

    public static readonly StateRoute Blackhole = new("blackhole");

    public static readonly StateRoute Filtered = new("filtered");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onBlackhole,
        Func<TResult> onFiltered,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Blackhole => onBlackhole(),
            _ when this == Filtered => onFiltered(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onBlackhole, Action onFiltered, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Blackhole) onBlackhole();
        else if (this == Filtered) onFiltered();
        else otherwise(Value);
    }
}
