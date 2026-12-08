using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAddresses operation.
/// </summary>
public sealed record DescribeAddressesOperationRequest
{
    public required ActionDescribeAddressesRequest Body { get; init; }
}
