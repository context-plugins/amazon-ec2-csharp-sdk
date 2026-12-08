using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of target that the application status check is associated with. Possible values: tag – The check applies to current and future instances with a matching tag key-value pair. instance-id – The check applies to a specific instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AssociationType>))]
public sealed class AssociationType : OpenStringEnum<AssociationType>
{
    private AssociationType(string value) : base(value)
    {
    }

    public static readonly AssociationType Tag = new("tag");

    public static readonly AssociationType InstanceId = new("instance-id");

    public TResult Match<TResult>(Func<TResult> onTag, Func<TResult> onInstanceId, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tag => onTag(),
            _ when this == InstanceId => onInstanceId(),
            _ => otherwise(Value)
        };

    public void Match(Action onTag, Action onInstanceId, Action<string> otherwise)
    {
        if (this == Tag) onTag();
        else if (this == InstanceId) onInstanceId();
        else otherwise(Value);
    }
}
