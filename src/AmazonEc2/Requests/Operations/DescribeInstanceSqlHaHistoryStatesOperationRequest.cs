using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeInstanceSqlHaHistoryStates operation.
/// </summary>
public sealed record DescribeInstanceSqlHaHistoryStatesOperationRequest
{
    public required ActionDescribeInstanceSqlHaHistoryStatesRequest Body { get; init; }
}
