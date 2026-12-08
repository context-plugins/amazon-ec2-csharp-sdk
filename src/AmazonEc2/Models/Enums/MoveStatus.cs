using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the Elastic IP address that's being moved or restored.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MoveStatus>))]
public sealed class MoveStatus : OpenStringEnum<MoveStatus>
{
    private MoveStatus(string value) : base(value)
    {
    }

    public static readonly MoveStatus MovingToVpc = new("movingToVpc");

    public static readonly MoveStatus RestoringToClassic = new("restoringToClassic");

    public TResult Match<TResult>(Func<TResult> onMovingToVpc,
        Func<TResult> onRestoringToClassic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MovingToVpc => onMovingToVpc(),
            _ when this == RestoringToClassic => onRestoringToClassic(),
            _ => otherwise(Value)
        };

    public void Match(Action onMovingToVpc, Action onRestoringToClassic, Action<string> otherwise)
    {
        if (this == MovingToVpc) onMovingToVpc();
        else if (this == RestoringToClassic) onRestoringToClassic();
        else otherwise(Value);
    }
}
