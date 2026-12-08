using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessTrustProviderApi;

/// <summary>
/// The inputs of the CreateVerifiedAccessTrustProvider operation.
/// </summary>
public sealed record CreateVerifiedAccessTrustProviderOperationRequest
{
    public required ActionCreateVerifiedAccessTrustProviderRequest Body { get; init; }
}
