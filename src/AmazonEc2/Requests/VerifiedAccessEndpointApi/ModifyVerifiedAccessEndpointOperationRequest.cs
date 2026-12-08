using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessEndpointApi;

/// <summary>
/// The inputs of the ModifyVerifiedAccessEndpoint operation.
/// </summary>
public sealed record ModifyVerifiedAccessEndpointOperationRequest
{
    public required ActionModifyVerifiedAccessEndpointRequest Body { get; init; }
}
