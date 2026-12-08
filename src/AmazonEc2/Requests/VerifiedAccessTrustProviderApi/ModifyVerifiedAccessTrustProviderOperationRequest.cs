using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessTrustProviderApi;

/// <summary>
/// The inputs of the ModifyVerifiedAccessTrustProvider operation.
/// </summary>
public sealed record ModifyVerifiedAccessTrustProviderOperationRequest
{
    public required ActionModifyVerifiedAccessTrustProviderRequest Body { get; init; }
}
