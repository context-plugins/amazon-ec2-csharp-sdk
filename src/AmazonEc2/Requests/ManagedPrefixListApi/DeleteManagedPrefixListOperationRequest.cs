using AmazonEc2.Models;

namespace AmazonEc2.Requests.ManagedPrefixListApi;

/// <summary>
/// The inputs of the DeleteManagedPrefixList operation.
/// </summary>
public sealed record DeleteManagedPrefixListOperationRequest
{
    public required ActionDeleteManagedPrefixListRequest Body { get; init; }
}
