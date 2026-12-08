using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetVpcResourcesBlockingEncryptionEnforcement operation.
/// </summary>
public sealed record GetVpcResourcesBlockingEncryptionEnforcementOperationRequest
{
    public required ActionGetVpcResourcesBlockingEncryptionEnforcementRequest Body { get; init; }
}
