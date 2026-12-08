using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The route type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeTransitGatewayRoute>))]
public sealed class TypeTransitGatewayRoute : OpenStringEnum<TypeTransitGatewayRoute>
{
    private TypeTransitGatewayRoute(string value) : base(value)
    {
    }

    public static readonly TypeTransitGatewayRoute Static = new("static");

    public static readonly TypeTransitGatewayRoute Propagated = new("propagated");

    public static readonly TypeTransitGatewayRoute System = new("system");

    public TResult Match<TResult>(Func<TResult> onStatic,
        Func<TResult> onPropagated,
        Func<TResult> onSystem,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Static => onStatic(),
            _ when this == Propagated => onPropagated(),
            _ when this == System => onSystem(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatic, Action onPropagated, Action onSystem, Action<string> otherwise)
    {
        if (this == Static) onStatic();
        else if (this == Propagated) onPropagated();
        else if (this == System) onSystem();
        else otherwise(Value);
    }
}
