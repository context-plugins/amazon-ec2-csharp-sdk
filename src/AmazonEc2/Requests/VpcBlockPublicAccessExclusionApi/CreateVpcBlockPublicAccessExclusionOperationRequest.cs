using AmazonEc2.Models;

namespace AmazonEc2.Requests.VpcBlockPublicAccessExclusionApi;

/// <summary>
/// The inputs of the CreateVpcBlockPublicAccessExclusion operation.
/// </summary>
public sealed record CreateVpcBlockPublicAccessExclusionOperationRequest
{
    public required ActionCreateVpcBlockPublicAccessExclusionRequest Body { get; init; }
}
