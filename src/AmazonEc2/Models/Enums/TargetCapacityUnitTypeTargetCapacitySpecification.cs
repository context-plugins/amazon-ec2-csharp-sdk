using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The unit for the target capacity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetCapacityUnitTypeTargetCapacitySpecification>))]
public sealed class TargetCapacityUnitTypeTargetCapacitySpecification : OpenStringEnum<TargetCapacityUnitTypeTargetCapacitySpecification>
{
    private TargetCapacityUnitTypeTargetCapacitySpecification(string value) : base(value)
    {
    }

    public static readonly TargetCapacityUnitTypeTargetCapacitySpecification Vcpu = new("vcpu");

    public static readonly TargetCapacityUnitTypeTargetCapacitySpecification MemoryMib = new("memory-mib");

    public static readonly TargetCapacityUnitTypeTargetCapacitySpecification Units = new("units");

    public TResult Match<TResult>(Func<TResult> onVcpu,
        Func<TResult> onMemoryMib,
        Func<TResult> onUnits,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vcpu => onVcpu(),
            _ when this == MemoryMib => onMemoryMib(),
            _ when this == Units => onUnits(),
            _ => otherwise(Value)
        };

    public void Match(Action onVcpu, Action onMemoryMib, Action onUnits, Action<string> otherwise)
    {
        if (this == Vcpu) onVcpu();
        else if (this == MemoryMib) onMemoryMib();
        else if (this == Units) onUnits();
        else otherwise(Value);
    }
}
