using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AssignIpv6Addresses operation.
/// </summary>
public sealed record AssignIpv6AddressesOperationRequest
{
    public required ActionAssignIpv6AddressesRequest Body { get; init; }
}
