using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPoolApi;

/// <summary>
/// The inputs of the ModifyIpamPool operation.
/// </summary>
public sealed record ModifyIpamPoolOperationRequest
{
    public required ActionModifyIpamPoolRequest Body { get; init; }
}
