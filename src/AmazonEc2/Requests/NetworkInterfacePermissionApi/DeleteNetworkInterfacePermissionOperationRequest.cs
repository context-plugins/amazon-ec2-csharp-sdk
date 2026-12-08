using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfacePermissionApi;

/// <summary>
/// The inputs of the DeleteNetworkInterfacePermission operation.
/// </summary>
public sealed record DeleteNetworkInterfacePermissionOperationRequest
{
    public required ActionDeleteNetworkInterfacePermissionRequest Body { get; init; }
}
