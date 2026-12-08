using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies the cancellation charge type to apply when cancelling a future-dated Capacity Reservation during its commitment duration. Possible values include commitment-wind-down, which continues billing for the remaining commitment duration without delivering capacity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplyCancellationCharges>))]
public sealed class ApplyCancellationCharges : OpenStringEnum<ApplyCancellationCharges>
{
    private ApplyCancellationCharges(string value) : base(value)
    {
    }

    public static readonly ApplyCancellationCharges CommitmentWindDown = new("commitment-wind-down");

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
