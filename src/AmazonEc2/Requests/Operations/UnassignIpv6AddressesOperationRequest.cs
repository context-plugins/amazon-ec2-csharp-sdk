using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the UnassignIpv6Addresses operation.
/// </summary>
public sealed record UnassignIpv6AddressesOperationRequest
{
    public required ActionUnassignIpv6AddressesRequest Body { get; init; }
}
