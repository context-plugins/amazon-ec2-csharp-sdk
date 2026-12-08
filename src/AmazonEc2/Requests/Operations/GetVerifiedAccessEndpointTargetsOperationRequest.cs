using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetVerifiedAccessEndpointTargets operation.
/// </summary>
public sealed record GetVerifiedAccessEndpointTargetsOperationRequest
{
    public required ActionGetVerifiedAccessEndpointTargetsRequest Body { get; init; }
}
