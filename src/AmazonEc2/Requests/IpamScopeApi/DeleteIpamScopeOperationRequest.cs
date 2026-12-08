using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamScopeApi;

/// <summary>
/// The inputs of the DeleteIpamScope operation.
/// </summary>
public sealed record DeleteIpamScopeOperationRequest
{
    public required ActionDeleteIpamScopeRequest Body { get; init; }
}
