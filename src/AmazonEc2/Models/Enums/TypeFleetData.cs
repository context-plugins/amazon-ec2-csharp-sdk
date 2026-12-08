using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of request. Indicates whether the EC2 Fleet only requests the target capacity, or also attempts to maintain it. If you request a certain target capacity, EC2 Fleet only places the required requests; it does not attempt to replenish instances if capacity is diminished, and it does not submit requests in alternative capacity pools if capacity is unavailable. To maintain a certain target capacity, EC2 Fleet places the required requests to meet this target capacity. It also automatically replenishes any interrupted Spot Instances. Default: maintain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFleetData>))]
public sealed class TypeFleetData : OpenStringEnum<TypeFleetData>
{
    private TypeFleetData(string value) : base(value)
    {
    }

    public static readonly TypeFleetData Request = new("request");

    public static readonly TypeFleetData Maintain = new("maintain");

    public static readonly TypeFleetData Instant = new("instant");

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
