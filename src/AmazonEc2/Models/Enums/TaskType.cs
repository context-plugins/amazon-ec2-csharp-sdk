using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskType>))]
public sealed class TaskType : OpenStringEnum<TaskType>
{
    private TaskType(string value) : base(value)
    {
    }

    public static readonly TaskType SipModification = new("sip-modification");

    public static readonly TaskType VolumeOwnershipDelegation = new("volume-ownership-delegation");

    public TResult Match<TResult>(Func<TResult> onSipModification,
        Func<TResult> onVolumeOwnershipDelegation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SipModification => onSipModification(),
            _ when this == VolumeOwnershipDelegation => onVolumeOwnershipDelegation(),
            _ => otherwise(Value)
        };

    public void Match(Action onSipModification, Action onVolumeOwnershipDelegation, Action<string> otherwise)
    {
        if (this == SipModification) onSipModification();
        else if (this == VolumeOwnershipDelegation) onVolumeOwnershipDelegation();
        else otherwise(Value);
    }
}
