using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The chronological order to return results in. Valid values: forward | reverse.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChronologicalOrder>))]
public sealed class ChronologicalOrder : OpenStringEnum<ChronologicalOrder>
{
    private ChronologicalOrder(string value) : base(value)
    {
    }

    public static readonly ChronologicalOrder Forward = new("forward");

    public static readonly ChronologicalOrder Reverse = new("reverse");

    public TResult Match<TResult>(Func<TResult> onForward, Func<TResult> onReverse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Forward => onForward(),
            _ when this == Reverse => onReverse(),
            _ => otherwise(Value)
        };

    public void Match(Action onForward, Action onReverse, Action<string> otherwise)
    {
        if (this == Forward) onForward();
        else if (this == Reverse) onReverse();
        else otherwise(Value);
    }
}
