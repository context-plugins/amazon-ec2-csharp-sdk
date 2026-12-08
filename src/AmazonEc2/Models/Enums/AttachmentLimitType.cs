using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether the instance type features a shared or dedicated Amazon EBS volume attachment limit. For more information, see Amazon EBS volume limits for Amazon EC2 instances in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttachmentLimitType>))]
public sealed class AttachmentLimitType : OpenStringEnum<AttachmentLimitType>
{
    private AttachmentLimitType(string value) : base(value)
    {
    }

    public static readonly AttachmentLimitType Shared = new("shared");

    public static readonly AttachmentLimitType Dedicated = new("dedicated");

    public TResult Match<TResult>(Func<TResult> onShared, Func<TResult> onDedicated, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Shared => onShared(),
            _ when this == Dedicated => onDedicated(),
            _ => otherwise(Value)
        };

    public void Match(Action onShared, Action onDedicated, Action<string> otherwise)
    {
        if (this == Shared) onShared();
        else if (this == Dedicated) onDedicated();
        else otherwise(Value);
    }
}
