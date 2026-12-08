using AmazonEc2.Models;

namespace AmazonEc2.Requests.ManagedPrefixListApi;

/// <summary>
/// The inputs of the DescribeManagedPrefixLists operation.
/// </summary>
public sealed record DescribeManagedPrefixListsOperationRequest
{
    public required ActionDescribeManagedPrefixListsRequest Body { get; init; }
}
