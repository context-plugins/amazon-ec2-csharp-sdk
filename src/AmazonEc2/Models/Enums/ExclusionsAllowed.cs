using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Determines if exclusions are allowed. If you have enabled VPC BPA at the Organization level, exclusions may be not-allowed. Otherwise, they are allowed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExclusionsAllowed>))]
public sealed class ExclusionsAllowed : OpenStringEnum<ExclusionsAllowed>
{
    private ExclusionsAllowed(string value) : base(value)
    {
    }

    public static readonly ExclusionsAllowed Allowed = new("allowed");

    public static readonly ExclusionsAllowed NotAllowed = new("not-allowed");

    public TResult Match<TResult>(Func<TResult> onAllowed,
        Func<TResult> onNotAllowed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allowed => onAllowed(),
            _ when this == NotAllowed => onNotAllowed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllowed, Action onNotAllowed, Action<string> otherwise)
    {
        if (this == Allowed) onAllowed();
        else if (this == NotAllowed) onNotAllowed();
        else otherwise(Value);
    }
}
