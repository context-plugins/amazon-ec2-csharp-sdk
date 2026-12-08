using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessInstanceApi;

/// <summary>
/// The inputs of the DescribeVerifiedAccessInstances operation.
/// </summary>
public sealed record DescribeVerifiedAccessInstancesOperationRequest
{
    public required ActionDescribeVerifiedAccessInstancesRequest Body { get; init; }
}
