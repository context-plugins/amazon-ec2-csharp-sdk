using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcBlockPublicAccessExclusionApi;

/// <summary>
/// The inputs of the ModifyVpcBlockPublicAccessExclusion operation.
/// </summary>
public sealed record ModifyVpcBlockPublicAccessExclusionOperationRequest
{
    public required ActionModifyVpcBlockPublicAccessExclusionRequest Body { get; init; }
}
