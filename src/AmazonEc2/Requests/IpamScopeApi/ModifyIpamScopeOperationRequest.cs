using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamScopeApi;

/// <summary>
/// The inputs of the ModifyIpamScope operation.
/// </summary>
public sealed record ModifyIpamScopeOperationRequest
{
    public required ActionModifyIpamScopeRequest Body { get; init; }
}
