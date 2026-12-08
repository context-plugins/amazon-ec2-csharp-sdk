using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The move status for the IP address.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRestoreAddressToClassicResult>))]
public sealed class StatusRestoreAddressToClassicResult : OpenStringEnum<StatusRestoreAddressToClassicResult>
{
    private StatusRestoreAddressToClassicResult(string value) : base(value)
    {
    }

    public static readonly StatusRestoreAddressToClassicResult MoveInProgress = new("MoveInProgress");

    public static readonly StatusRestoreAddressToClassicResult InVpc = new("InVpc");

    public static readonly StatusRestoreAddressToClassicResult InClassic = new("InClassic");

    public TResult Match<TResult>(Func<TResult> onMoveInProgress,
        Func<TResult> onInVpc,
        Func<TResult> onInClassic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MoveInProgress => onMoveInProgress(),
            _ when this == InVpc => onInVpc(),
            _ when this == InClassic => onInClassic(),
            _ => otherwise(Value)
        };

    public void Match(Action onMoveInProgress, Action onInVpc, Action onInClassic, Action<string> otherwise)
    {
        if (this == MoveInProgress) onMoveInProgress();
        else if (this == InVpc) onInVpc();
        else if (this == InClassic) onInClassic();
        else otherwise(Value);
    }
}
