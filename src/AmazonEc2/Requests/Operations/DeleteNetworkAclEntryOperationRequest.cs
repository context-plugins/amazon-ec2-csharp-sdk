using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DeleteNetworkAclEntry operation.
/// </summary>
public sealed record DeleteNetworkAclEntryOperationRequest
{
    public required ActionDeleteNetworkAclEntryRequest Body { get; init; }
}
