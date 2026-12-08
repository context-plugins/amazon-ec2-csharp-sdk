using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The overlap status of an IPAM resource. The overlap status tells you if the CIDR for a resource overlaps with another CIDR in the scope. For more information on overlap statuses, see Monitor CIDR usage by resource in the Amazon VPC IPAM User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceOverlapStatus>))]
public sealed class ResourceOverlapStatus : OpenStringEnum<ResourceOverlapStatus>
{
    private ResourceOverlapStatus(string value) : base(value)
    {
    }

    public static readonly ResourceOverlapStatus Overlapping = new("overlapping");

    public static readonly ResourceOverlapStatus Nonoverlapping = new("nonoverlapping");

    public static readonly ResourceOverlapStatus Ignored = new("ignored");

    public TResult Match<TResult>(Func<TResult> onOverlapping,
        Func<TResult> onNonoverlapping,
        Func<TResult> onIgnored,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Overlapping => onOverlapping(),
            _ when this == Nonoverlapping => onNonoverlapping(),
            _ when this == Ignored => onIgnored(),
            _ => otherwise(Value)
        };

    public void Match(Action onOverlapping, Action onNonoverlapping, Action onIgnored, Action<string> otherwise)
    {
        if (this == Overlapping) onOverlapping();
        else if (this == Nonoverlapping) onNonoverlapping();
        else if (this == Ignored) onIgnored();
        else otherwise(Value);
    }
}
