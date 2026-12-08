using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointConnectionNotification;

/// <summary>
/// The inputs of the ModifyVpcEndpointConnectionNotification operation.
/// </summary>
public sealed record ModifyVpcEndpointConnectionNotificationOperationRequest
{
    public required ActionModifyVpcEndpointConnectionNotificationRequest Body { get; init; }
}
