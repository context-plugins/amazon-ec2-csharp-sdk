using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkAclApi;

/// <summary>
/// The inputs of the DeleteNetworkAcl operation.
/// </summary>
public sealed record DeleteNetworkAclOperationRequest
{
    public required ActionDeleteNetworkAclRequest Body { get; init; }
}
