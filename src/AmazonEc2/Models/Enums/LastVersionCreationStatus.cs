using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status for the last time a version was created. Each version is a snapshot of what CIDRs matched your rules at that moment in time. The version number increments every time the CIDR list changes due to infrastructure changes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LastVersionCreationStatus>))]
public sealed class LastVersionCreationStatus : OpenStringEnum<LastVersionCreationStatus>
{
    private LastVersionCreationStatus(string value) : base(value)
    {
    }

    public static readonly LastVersionCreationStatus Pending = new("pending");

    public static readonly LastVersionCreationStatus Success = new("success");

    public static readonly LastVersionCreationStatus Failure = new("failure");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onSuccess,
        Func<TResult> onFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Success => onSuccess(),
            _ when this == Failure => onFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onSuccess, Action onFailure, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Success) onSuccess();
        else if (this == Failure) onFailure();
        else otherwise(Value);
    }
}
