using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of cancellation charge. Possible values include commitment-wind-down.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CancellationType>))]
public sealed class CancellationType : OpenStringEnum<CancellationType>
{
    private CancellationType(string value) : base(value)
    {
    }

    public static readonly CancellationType CommitmentWindDown = new("commitment-wind-down");

    public TResult Match<TResult>(Func<TResult> onCommitmentWindDown, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CommitmentWindDown => onCommitmentWindDown(),
            _ => otherwise(Value)
        };

    public void Match(Action onCommitmentWindDown, Action<string> otherwise)
    {
        if (this == CommitmentWindDown) onCommitmentWindDown();
        else otherwise(Value);
    }
}
