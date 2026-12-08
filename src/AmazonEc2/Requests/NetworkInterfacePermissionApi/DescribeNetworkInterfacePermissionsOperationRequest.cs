using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfacePermissionApi;

/// <summary>
/// The inputs of the DescribeNetworkInterfacePermissions operation.
/// </summary>
public sealed record DescribeNetworkInterfacePermissionsOperationRequest
{
    public required ActionDescribeNetworkInterfacePermissionsRequest Body { get; init; }
}
