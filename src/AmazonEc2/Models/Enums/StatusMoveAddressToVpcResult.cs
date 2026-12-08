using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the move of the IP address.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusMoveAddressToVpcResult>))]
public sealed class StatusMoveAddressToVpcResult : OpenStringEnum<StatusMoveAddressToVpcResult>
{
    private StatusMoveAddressToVpcResult(string value) : base(value)
    {
    }

    public static readonly StatusMoveAddressToVpcResult MoveInProgress = new("MoveInProgress");

    public static readonly StatusMoveAddressToVpcResult InVpc = new("InVpc");

    public static readonly StatusMoveAddressToVpcResult InClassic = new("InClassic");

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
