using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyAddressAttribute operation.
/// </summary>
public sealed record ModifyAddressAttributeOperationRequest
{
    public required ActionModifyAddressAttributeRequest Body { get; init; }
}
