using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfacePermissionApi;

/// <summary>
/// The inputs of the CreateNetworkInterfacePermission operation.
/// </summary>
public sealed record CreateNetworkInterfacePermissionOperationRequest
{
    public required ActionCreateNetworkInterfacePermissionRequest Body { get; init; }
}
