using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessGroupApi;

/// <summary>
/// The inputs of the CreateVerifiedAccessGroup operation.
/// </summary>
public sealed record CreateVerifiedAccessGroupOperationRequest
{
    public required ActionCreateVerifiedAccessGroupRequest Body { get; init; }
}
