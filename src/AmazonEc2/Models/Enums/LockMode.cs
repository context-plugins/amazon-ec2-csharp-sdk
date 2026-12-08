using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The mode in which to lock the snapshot. Specify one of the following: governance - Locks the snapshot in governance mode. Snapshots locked in governance mode can't be deleted until one of the following conditions are met: The lock duration expires. The snapshot is unlocked by a user with the appropriate permissions. Users with the appropriate IAM permissions can unlock the snapshot, increase or decrease the lock duration, and change the lock mode to compliance at any time. If you lock a snapshot in governance mode, omit CoolOffPeriod. compliance - Locks the snapshot in compliance mode. Snapsho
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LockMode>))]
public sealed class LockMode : OpenStringEnum<LockMode>
{
    private LockMode(string value) : base(value)
    {
    }

    public static readonly LockMode Compliance = new("compliance");

    public static readonly LockMode Governance = new("governance");

    public TResult Match<TResult>(Func<TResult> onCompliance,
        Func<TResult> onGovernance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Compliance => onCompliance(),
            _ when this == Governance => onGovernance(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompliance, Action onGovernance, Action<string> otherwise)
    {
        if (this == Compliance) onCompliance();
        else if (this == Governance) onGovernance();
        else otherwise(Value);
    }
}
