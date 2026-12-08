using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessTrustProviderApi;

/// <summary>
/// The inputs of the DetachVerifiedAccessTrustProvider operation.
/// </summary>
public sealed record DetachVerifiedAccessTrustProviderOperationRequest
{
    public required ActionDetachVerifiedAccessTrustProviderRequest Body { get; init; }
}
