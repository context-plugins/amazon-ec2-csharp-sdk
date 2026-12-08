using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeMovingAddresses operation.
/// </summary>
public sealed record DescribeMovingAddressesOperationRequest
{
    public required ActionDescribeMovingAddressesRequest Body { get; init; }
}
