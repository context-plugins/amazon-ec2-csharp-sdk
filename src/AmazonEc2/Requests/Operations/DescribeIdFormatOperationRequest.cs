using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeIdFormat operation.
/// </summary>
public sealed record DescribeIdFormatOperationRequest
{
    public required ActionDescribeIdFormatRequest Body { get; init; }
}
