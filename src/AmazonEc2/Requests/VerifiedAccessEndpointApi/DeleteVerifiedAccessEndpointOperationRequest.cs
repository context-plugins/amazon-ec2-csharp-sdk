using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessEndpointApi;

/// <summary>
/// The inputs of the DeleteVerifiedAccessEndpoint operation.
/// </summary>
public sealed record DeleteVerifiedAccessEndpointOperationRequest
{
    public required ActionDeleteVerifiedAccessEndpointRequest Body { get; init; }
}
