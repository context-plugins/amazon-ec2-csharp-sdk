using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessGroupApi;

/// <summary>
/// The inputs of the ModifyVerifiedAccessGroup operation.
/// </summary>
public sealed record ModifyVerifiedAccessGroupOperationRequest
{
    public required ActionModifyVerifiedAccessGroupRequest Body { get; init; }
}
