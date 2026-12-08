using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifySubnetAttribute operation.
/// </summary>
public sealed record ModifySubnetAttributeOperationRequest
{
    public required ActionModifySubnetAttributeRequest Body { get; init; }
}
