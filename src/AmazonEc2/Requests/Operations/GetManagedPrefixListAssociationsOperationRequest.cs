using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetManagedPrefixListAssociations operation.
/// </summary>
public sealed record GetManagedPrefixListAssociationsOperationRequest
{
    public required ActionGetManagedPrefixListAssociationsRequest Body { get; init; }
}
