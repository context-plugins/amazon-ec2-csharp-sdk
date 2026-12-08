using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyIdentityIdFormat operation.
/// </summary>
public sealed record ModifyIdentityIdFormatOperationRequest
{
    public required ActionModifyIdentityIdFormatRequest Body { get; init; }
}
