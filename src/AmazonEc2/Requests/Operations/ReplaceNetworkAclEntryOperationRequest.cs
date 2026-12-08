using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReplaceNetworkAclEntry operation.
/// </summary>
public sealed record ReplaceNetworkAclEntryOperationRequest
{
    public required ActionReplaceNetworkAclEntryRequest Body { get; init; }
}
