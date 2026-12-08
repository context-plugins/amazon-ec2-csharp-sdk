using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribePrefixLists operation.
/// </summary>
public sealed record DescribePrefixListsOperationRequest
{
    public required ActionDescribePrefixListsRequest Body { get; init; }
}
