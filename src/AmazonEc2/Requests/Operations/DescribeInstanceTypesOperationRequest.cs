using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeInstanceTypes operation.
/// </summary>
public sealed record DescribeInstanceTypesOperationRequest
{
    public required ActionDescribeInstanceTypesRequest Body { get; init; }
}
