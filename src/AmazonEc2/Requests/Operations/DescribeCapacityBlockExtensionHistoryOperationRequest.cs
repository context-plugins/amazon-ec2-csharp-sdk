using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCapacityBlockExtensionHistory operation.
/// </summary>
public sealed record DescribeCapacityBlockExtensionHistoryOperationRequest
{
    public required ActionDescribeCapacityBlockExtensionHistoryRequest Body { get; init; }
}
