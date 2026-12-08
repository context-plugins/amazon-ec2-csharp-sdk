using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeApplicationStatus operation.
/// </summary>
public sealed record DescribeApplicationStatusOperationRequest
{
    public required ActionDescribeApplicationStatusRequest Body { get; init; }
}
