using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessInstanceApi;

/// <summary>
/// The inputs of the CreateVerifiedAccessInstance operation.
/// </summary>
public sealed record CreateVerifiedAccessInstanceOperationRequest
{
    public required ActionCreateVerifiedAccessInstanceRequest Body { get; init; }
}
