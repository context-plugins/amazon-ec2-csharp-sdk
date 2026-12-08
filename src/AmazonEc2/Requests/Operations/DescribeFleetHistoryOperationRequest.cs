using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeFleetHistory operation.
/// </summary>
public sealed record DescribeFleetHistoryOperationRequest
{
    public required ActionDescribeFleetHistoryRequest Body { get; init; }
}
