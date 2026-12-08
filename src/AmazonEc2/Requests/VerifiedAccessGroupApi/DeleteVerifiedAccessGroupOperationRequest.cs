using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessGroupApi;

/// <summary>
/// The inputs of the DeleteVerifiedAccessGroup operation.
/// </summary>
public sealed record DeleteVerifiedAccessGroupOperationRequest
{
    public required ActionDeleteVerifiedAccessGroupRequest Body { get; init; }
}
