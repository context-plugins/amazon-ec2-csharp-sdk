using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The unit for CapacityAmount.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityUnit>))]
public sealed class CapacityUnit : OpenStringEnum<CapacityUnit>
{
    private CapacityUnit(string value) : base(value)
    {
    }

    public static readonly CapacityUnit Vcpus = new("vcpus");

    public static readonly CapacityUnit Instances = new("instances");

    public TResult Match<TResult>(Func<TResult> onVcpus, Func<TResult> onInstances, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vcpus => onVcpus(),
            _ when this == Instances => onInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onVcpus, Action onInstances, Action<string> otherwise)
    {
        if (this == Vcpus) onVcpus();
        else if (this == Instances) onInstances();
        else otherwise(Value);
    }
}
