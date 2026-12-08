using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAccountAttributes operation.
/// </summary>
public sealed record DescribeAccountAttributesOperationRequest
{
    public required ActionDescribeAccountAttributesRequest Body { get; init; }
}
