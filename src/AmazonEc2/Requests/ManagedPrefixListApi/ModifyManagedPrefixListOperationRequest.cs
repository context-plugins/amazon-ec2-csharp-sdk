using AmazonEc2.Models;

namespace AmazonEc2.Requests.ManagedPrefixListApi;

/// <summary>
/// The inputs of the ModifyManagedPrefixList operation.
/// </summary>
public sealed record ModifyManagedPrefixListOperationRequest
{
    public required ActionModifyManagedPrefixListRequest Body { get; init; }
}
