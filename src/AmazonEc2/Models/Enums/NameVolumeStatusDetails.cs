using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The name of the volume status. io-enabled - Indicates the volume I/O status. For more information, see Amazon EBS volume status checks. io-performance - Indicates the volume performance status. For more information, see Amazon EBS volume status checks. initialization-state - Indicates the status of the volume initialization process. For more information, see Initialize Amazon EBS volumes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameVolumeStatusDetails>))]
public sealed class NameVolumeStatusDetails : OpenStringEnum<NameVolumeStatusDetails>
{
    private NameVolumeStatusDetails(string value) : base(value)
    {
    }

    public static readonly NameVolumeStatusDetails IoEnabled = new("io-enabled");

    public static readonly NameVolumeStatusDetails IoPerformance = new("io-performance");

    public static readonly NameVolumeStatusDetails InitializationState = new("initialization-state");

    public TResult Match<TResult>(Func<TResult> onIoEnabled,
        Func<TResult> onIoPerformance,
        Func<TResult> onInitializationState,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IoEnabled => onIoEnabled(),
            _ when this == IoPerformance => onIoPerformance(),
            _ when this == InitializationState => onInitializationState(),
            _ => otherwise(Value)
        };

    public void Match(Action onIoEnabled,
        Action onIoPerformance,
        Action onInitializationState,
        Action<string> otherwise)
    {
        if (this == IoEnabled) onIoEnabled();
        else if (this == IoPerformance) onIoPerformance();
        else if (this == InitializationState) onInitializationState();
        else otherwise(Value);
    }
}
