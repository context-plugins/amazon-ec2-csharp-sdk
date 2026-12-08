using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The route type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonElasticComputeCloudLocalGatewayRouteApi>))]
public sealed class TypeAmazonElasticComputeCloudLocalGatewayRouteApi : OpenStringEnum<TypeAmazonElasticComputeCloudLocalGatewayRouteApi>
{
    private TypeAmazonElasticComputeCloudLocalGatewayRouteApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonElasticComputeCloudLocalGatewayRouteApi Static = new("static");

    public static readonly TypeAmazonElasticComputeCloudLocalGatewayRouteApi Propagated = new("propagated");

    public TResult Match<TResult>(Func<TResult> onStatic,
        Func<TResult> onPropagated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Static => onStatic(),
            _ when this == Propagated => onPropagated(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatic, Action onPropagated, Action<string> otherwise)
    {
        if (this == Static) onStatic();
        else if (this == Propagated) onPropagated();
        else otherwise(Value);
    }
}
