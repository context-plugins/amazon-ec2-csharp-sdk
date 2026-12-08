using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeApplicationStatusCheckAssociations operation.
/// </summary>
public sealed record DescribeApplicationStatusCheckAssociationsOperationRequest
{
    public required ActionDescribeApplicationStatusCheckAssociationsRequest Body { get; init; }
}
