using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeReservedInstancesModifications operation.
/// </summary>
public sealed record DescribeReservedInstancesModificationsOperationRequest
{
    public required ActionDescribeReservedInstancesModificationsRequest Body { get; init; }
}
