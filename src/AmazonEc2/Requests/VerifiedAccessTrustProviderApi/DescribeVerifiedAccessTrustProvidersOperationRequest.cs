using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessTrustProviderApi;

/// <summary>
/// The inputs of the DescribeVerifiedAccessTrustProviders operation.
/// </summary>
public sealed record DescribeVerifiedAccessTrustProvidersOperationRequest
{
    public required ActionDescribeVerifiedAccessTrustProvidersRequest Body { get; init; }
}
