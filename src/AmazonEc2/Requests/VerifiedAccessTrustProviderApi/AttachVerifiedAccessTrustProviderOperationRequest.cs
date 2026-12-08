using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessTrustProviderApi;

/// <summary>
/// The inputs of the AttachVerifiedAccessTrustProvider operation.
/// </summary>
public sealed record AttachVerifiedAccessTrustProviderOperationRequest
{
    public required ActionAttachVerifiedAccessTrustProviderRequest Body { get; init; }
}
