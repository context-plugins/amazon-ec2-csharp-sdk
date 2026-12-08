using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RestoreManagedPrefixListVersion operation.
/// </summary>
public sealed record RestoreManagedPrefixListVersionOperationRequest
{
    public required ActionRestoreManagedPrefixListVersionRequest Body { get; init; }
}
