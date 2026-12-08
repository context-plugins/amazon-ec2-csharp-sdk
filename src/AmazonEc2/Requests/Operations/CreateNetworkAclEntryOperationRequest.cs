using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the CreateNetworkAclEntry operation.
/// </summary>
public sealed record CreateNetworkAclEntryOperationRequest
{
    public required ActionCreateNetworkAclEntryRequest Body { get; init; }
}
