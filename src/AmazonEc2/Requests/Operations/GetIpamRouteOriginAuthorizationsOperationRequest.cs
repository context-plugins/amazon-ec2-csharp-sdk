using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamRouteOriginAuthorizations operation.
/// </summary>
public sealed record GetIpamRouteOriginAuthorizationsOperationRequest
{
    public required ActionGetIpamRouteOriginAuthorizationsRequest Body { get; init; }
}
