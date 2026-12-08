using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the snapshot lock. Valid states include: compliance-cooloff - The snapshot has been locked in compliance mode but it is still within the cooling-off period. The snapshot can't be deleted, but it can be unlocked and the lock settings can be modified by users with appropriate permissions. governance - The snapshot is locked in governance mode. The snapshot can't be deleted, but it can be unlocked and the lock settings can be modified by users with appropriate permissions. compliance - The snapshot is locked in compliance mode and the cooling-off period has expired. The snapshot can'
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LockState>))]
public sealed class LockState : OpenStringEnum<LockState>
{
    private LockState(string value) : base(value)
    {
    }

    public static readonly LockState Compliance = new("compliance");

    public static readonly LockState Governance = new("governance");

    public static readonly LockState ComplianceCooloff = new("compliance-cooloff");

    public static readonly LockState Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onCompliance,
        Func<TResult> onGovernance,
        Func<TResult> onComplianceCooloff,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Compliance => onCompliance(),
            _ when this == Governance => onGovernance(),
            _ when this == ComplianceCooloff => onComplianceCooloff(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompliance,
        Action onGovernance,
        Action onComplianceCooloff,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Compliance) onCompliance();
        else if (this == Governance) onGovernance();
        else if (this == ComplianceCooloff) onComplianceCooloff();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
