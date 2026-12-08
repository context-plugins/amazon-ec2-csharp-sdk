using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessInstanceApi;

/// <summary>
/// The inputs of the DeleteVerifiedAccessInstance operation.
/// </summary>
public sealed record DeleteVerifiedAccessInstanceOperationRequest
{
    public required ActionDeleteVerifiedAccessInstanceRequest Body { get; init; }
}
