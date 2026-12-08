using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The spread level for the placement group. Only Outpost placement groups can be spread across hosts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpreadLevelPlacementGroup>))]
public sealed class SpreadLevelPlacementGroup : OpenStringEnum<SpreadLevelPlacementGroup>
{
    private SpreadLevelPlacementGroup(string value) : base(value)
    {
    }

    public static readonly SpreadLevelPlacementGroup Host = new("host");

    public static readonly SpreadLevelPlacementGroup Rack = new("rack");

    public TResult Match<TResult>(Func<TResult> onHost, Func<TResult> onRack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Host => onHost(),
            _ when this == Rack => onRack(),
            _ => otherwise(Value)
        };

    public void Match(Action onHost, Action onRack, Action<string> otherwise)
    {
        if (this == Host) onHost();
        else if (this == Rack) onRack();
        else otherwise(Value);
    }
}
