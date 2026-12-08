using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeTrunkInterfaceAssociations operation.
/// </summary>
public sealed record DescribeTrunkInterfaceAssociationsOperationRequest
{
    public required ActionDescribeTrunkInterfaceAssociationsRequest Body { get; init; }
}
