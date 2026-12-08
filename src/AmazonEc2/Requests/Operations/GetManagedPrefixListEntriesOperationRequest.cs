using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetManagedPrefixListEntries operation.
/// </summary>
public sealed record GetManagedPrefixListEntriesOperationRequest
{
    public required ActionGetManagedPrefixListEntriesRequest Body { get; init; }
}
