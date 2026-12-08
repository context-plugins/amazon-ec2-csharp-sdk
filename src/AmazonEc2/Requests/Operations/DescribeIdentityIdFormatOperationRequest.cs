using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeIdentityIdFormat operation.
/// </summary>
public sealed record DescribeIdentityIdFormatOperationRequest
{
    public required ActionDescribeIdentityIdFormatRequest Body { get; init; }
}
