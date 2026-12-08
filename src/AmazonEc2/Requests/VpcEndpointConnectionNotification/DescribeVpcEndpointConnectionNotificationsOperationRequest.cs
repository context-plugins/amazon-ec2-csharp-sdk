using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointConnectionNotification;

/// <summary>
/// The inputs of the DescribeVpcEndpointConnectionNotifications operation.
/// </summary>
public sealed record DescribeVpcEndpointConnectionNotificationsOperationRequest
{
    public required ActionDescribeVpcEndpointConnectionNotificationsRequest Body { get; init; }
}
