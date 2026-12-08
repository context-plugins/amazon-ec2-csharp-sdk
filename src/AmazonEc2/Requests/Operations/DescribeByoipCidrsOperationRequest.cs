using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeByoipCidrs operation.
/// </summary>
public sealed record DescribeByoipCidrsOperationRequest
{
    public required ActionDescribeByoipCidrsRequest Body { get; init; }
}
