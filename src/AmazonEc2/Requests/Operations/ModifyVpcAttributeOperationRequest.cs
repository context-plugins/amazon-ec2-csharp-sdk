using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVpcAttribute operation.
/// </summary>
public sealed record ModifyVpcAttributeOperationRequest
{
    public required ActionModifyVpcAttributeRequest Body { get; init; }
}
