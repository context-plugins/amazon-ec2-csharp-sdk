using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyVpcBlockPublicAccessOptions operation.
/// </summary>
public sealed record ModifyVpcBlockPublicAccessOptionsOperationRequest
{
    public required ActionModifyVpcBlockPublicAccessOptionsRequest Body { get; init; }
}
