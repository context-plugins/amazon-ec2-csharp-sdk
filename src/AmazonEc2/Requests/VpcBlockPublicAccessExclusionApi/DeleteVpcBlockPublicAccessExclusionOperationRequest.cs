using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcBlockPublicAccessExclusionApi;

/// <summary>
/// The inputs of the DeleteVpcBlockPublicAccessExclusion operation.
/// </summary>
public sealed record DeleteVpcBlockPublicAccessExclusionOperationRequest
{
    public required ActionDeleteVpcBlockPublicAccessExclusionRequest Body { get; init; }
}
