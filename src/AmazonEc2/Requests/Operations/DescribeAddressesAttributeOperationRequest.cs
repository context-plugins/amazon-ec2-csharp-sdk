using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAddressesAttribute operation.
/// </summary>
public sealed record DescribeAddressesAttributeOperationRequest
{
    public required ActionDescribeAddressesAttributeRequest Body { get; init; }
}
