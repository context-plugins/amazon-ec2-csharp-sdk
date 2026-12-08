using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessTrustProviderApi;

/// <summary>
/// The inputs of the DeleteVerifiedAccessTrustProvider operation.
/// </summary>
public sealed record DeleteVerifiedAccessTrustProviderOperationRequest
{
    public required ActionDeleteVerifiedAccessTrustProviderRequest Body { get; init; }
}
