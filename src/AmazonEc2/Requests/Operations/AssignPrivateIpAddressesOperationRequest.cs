using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AssignPrivateIpAddresses operation.
/// </summary>
public sealed record AssignPrivateIpAddressesOperationRequest
{
    public required ActionAssignPrivateIpAddressesRequest Body { get; init; }
}
