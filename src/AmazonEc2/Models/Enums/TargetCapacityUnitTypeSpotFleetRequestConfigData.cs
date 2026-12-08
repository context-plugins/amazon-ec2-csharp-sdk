using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The unit for the target capacity. You can specify this parameter only when using attribute-based instance type selection. Default: units (the number of instances)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetCapacityUnitTypeSpotFleetRequestConfigData>))]
public sealed class TargetCapacityUnitTypeSpotFleetRequestConfigData : OpenStringEnum<TargetCapacityUnitTypeSpotFleetRequestConfigData>
{
    private TargetCapacityUnitTypeSpotFleetRequestConfigData(string value) : base(value)
    {
    }

    public static readonly TargetCapacityUnitTypeSpotFleetRequestConfigData Vcpu = new("vcpu");

    public static readonly TargetCapacityUnitTypeSpotFleetRequestConfigData MemoryMib = new("memory-mib");

    public static readonly TargetCapacityUnitTypeSpotFleetRequestConfigData Units = new("units");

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
