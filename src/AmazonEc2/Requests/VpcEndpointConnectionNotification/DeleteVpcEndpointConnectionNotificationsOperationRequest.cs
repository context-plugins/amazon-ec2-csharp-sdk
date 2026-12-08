using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcEndpointConnectionNotification;

/// <summary>
/// The inputs of the DeleteVpcEndpointConnectionNotifications operation.
/// </summary>
public sealed record DeleteVpcEndpointConnectionNotificationsOperationRequest
{
    public required ActionDeleteVpcEndpointConnectionNotificationsRequest Body { get; init; }
}
