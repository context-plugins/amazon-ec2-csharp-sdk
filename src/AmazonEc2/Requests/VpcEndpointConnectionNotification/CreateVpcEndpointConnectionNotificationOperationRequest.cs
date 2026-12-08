using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointConnectionNotification;

/// <summary>
/// The inputs of the CreateVpcEndpointConnectionNotification operation.
/// </summary>
public sealed record CreateVpcEndpointConnectionNotificationOperationRequest
{
    public required ActionCreateVpcEndpointConnectionNotificationRequest Body { get; init; }
}
