using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeIamInstanceProfileAssociations operation.
/// </summary>
public sealed record DescribeIamInstanceProfileAssociationsOperationRequest
{
    public required ActionDescribeIamInstanceProfileAssociationsRequest Body { get; init; }
}
