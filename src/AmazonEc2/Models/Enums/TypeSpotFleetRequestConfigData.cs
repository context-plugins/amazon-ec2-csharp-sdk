using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of request. Indicates whether the Spot Fleet only requests the target capacity or also attempts to maintain it. When this value is request, the Spot Fleet only places the required requests. It does not attempt to replenish Spot Instances if capacity is diminished, nor does it submit requests in alternative Spot pools if capacity is not available. When this value is maintain, the Spot Fleet maintains the target capacity. The Spot Fleet places the required requests to meet capacity and automatically replenishes any interrupted instances. Default: maintain. instant is listed but is not u
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSpotFleetRequestConfigData>))]
public sealed class TypeSpotFleetRequestConfigData : OpenStringEnum<TypeSpotFleetRequestConfigData>
{
    private TypeSpotFleetRequestConfigData(string value) : base(value)
    {
    }

    public static readonly TypeSpotFleetRequestConfigData Request = new("request");

    public static readonly TypeSpotFleetRequestConfigData Maintain = new("maintain");

    public static readonly TypeSpotFleetRequestConfigData Instant = new("instant");

    public TResult Match<TResult>(Func<TResult> onRequest,
        Func<TResult> onMaintain,
        Func<TResult> onInstant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Request => onRequest(),
            _ when this == Maintain => onMaintain(),
            _ when this == Instant => onInstant(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequest, Action onMaintain, Action onInstant, Action<string> otherwise)
    {
        if (this == Request) onRequest();
        else if (this == Maintain) onMaintain();
        else if (this == Instant) onInstant();
        else otherwise(Value);
    }
}
