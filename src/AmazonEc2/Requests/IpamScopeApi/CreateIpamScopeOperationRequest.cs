using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamScopeApi;

/// <summary>
/// The inputs of the CreateIpamScope operation.
/// </summary>
public sealed record CreateIpamScopeOperationRequest
{
    public required ActionCreateIpamScopeRequest Body { get; init; }
}
