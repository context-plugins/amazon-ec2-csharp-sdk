using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamPrefixListResolverVersionEntries operation.
/// </summary>
public sealed record GetIpamPrefixListResolverVersionEntriesOperationRequest
{
    public required ActionGetIpamPrefixListResolverVersionEntriesRequest Body { get; init; }
}
