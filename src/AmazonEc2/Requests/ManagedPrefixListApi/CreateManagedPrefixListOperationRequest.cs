using AmazonEc2.Models;

namespace AmazonEc2.Requests.ManagedPrefixListApi;

/// <summary>
/// The inputs of the CreateManagedPrefixList operation.
/// </summary>
public sealed record CreateManagedPrefixListOperationRequest
{
    public required ActionCreateManagedPrefixListRequest Body { get; init; }
}
