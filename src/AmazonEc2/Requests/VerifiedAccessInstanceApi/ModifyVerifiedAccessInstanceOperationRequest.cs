using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessInstanceApi;

/// <summary>
/// The inputs of the ModifyVerifiedAccessInstance operation.
/// </summary>
public sealed record ModifyVerifiedAccessInstanceOperationRequest
{
    public required ActionModifyVerifiedAccessInstanceRequest Body { get; init; }
}
