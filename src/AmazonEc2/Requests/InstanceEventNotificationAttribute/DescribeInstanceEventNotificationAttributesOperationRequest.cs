using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceEventNotificationAttribute;

/// <summary>
/// The inputs of the DescribeInstanceEventNotificationAttributes operation.
/// </summary>
public sealed record DescribeInstanceEventNotificationAttributesOperationRequest
{
    public required ActionDescribeInstanceEventNotificationAttributesRequest Body { get; init; }
}
