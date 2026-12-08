using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeInstanceSqlHaStates operation.
/// </summary>
public sealed record DescribeInstanceSqlHaStatesOperationRequest
{
    public required ActionDescribeInstanceSqlHaStatesRequest Body { get; init; }
}
