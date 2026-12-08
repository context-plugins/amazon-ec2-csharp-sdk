using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The source resource type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeWithoutCapacityreservation>))]
public sealed class ResourceTypeWithoutCapacityreservation : OpenStringEnum<ResourceTypeWithoutCapacityreservation>
{
    private ResourceTypeWithoutCapacityreservation(string value) : base(value)
    {
    }

    public static readonly ResourceTypeWithoutCapacityreservation Vpc = new("vpc");

    public TResult Match<TResult>(Func<TResult> onVpc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vpc => onVpc(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpc, Action<string> otherwise)
    {
        if (this == Vpc) onVpc();
        else otherwise(Value);
    }
}
