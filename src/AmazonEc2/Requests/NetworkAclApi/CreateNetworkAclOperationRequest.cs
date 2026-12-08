using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkAclApi;

/// <summary>
/// The inputs of the CreateNetworkAcl operation.
/// </summary>
public sealed record CreateNetworkAclOperationRequest
{
    public required ActionCreateNetworkAclRequest Body { get; init; }
}
