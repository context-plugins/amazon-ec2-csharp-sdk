using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Only for snapshot copies. Indicates whether the snapshot copy was created with a standard or time-based snapshot copy operation. Time-based snapshot copy operations complete within the completion duration specified in the request. Standard snapshot copy operations are completed on a best-effort basis. standard - The snapshot copy was created with a standard snapshot copy operation. time-based - The snapshot copy was created with a time-based snapshot copy operation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransferType>))]
public sealed class TransferType : OpenStringEnum<TransferType>
{
    private TransferType(string value) : base(value)
    {
    }

    public static readonly TransferType TimeBased = new("time-based");

    public static readonly TransferType Standard = new("standard");

    public TResult Match<TResult>(Func<TResult> onTimeBased,
        Func<TResult> onStandard,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TimeBased => onTimeBased(),
            _ when this == Standard => onStandard(),
            _ => otherwise(Value)
        };

    public void Match(Action onTimeBased, Action onStandard, Action<string> otherwise)
    {
        if (this == TimeBased) onTimeBased();
        else if (this == Standard) onStandard();
        else otherwise(Value);
    }
}
