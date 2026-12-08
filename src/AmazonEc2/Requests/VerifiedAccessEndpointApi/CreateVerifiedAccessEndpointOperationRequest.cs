using AmazonEc2.Models;

namespace AmazonEc2.Requests.VerifiedAccessEndpointApi;

/// <summary>
/// The inputs of the CreateVerifiedAccessEndpoint operation.
/// </summary>
public sealed record CreateVerifiedAccessEndpointOperationRequest
{
    public required ActionCreateVerifiedAccessEndpointRequest Body { get; init; }
}
