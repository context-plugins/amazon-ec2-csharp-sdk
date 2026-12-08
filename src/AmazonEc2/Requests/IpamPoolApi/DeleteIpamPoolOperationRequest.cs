using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPoolApi;

/// <summary>
/// The inputs of the DeleteIpamPool operation.
/// </summary>
public sealed record DeleteIpamPoolOperationRequest
{
    public required ActionDeleteIpamPoolRequest Body { get; init; }
}
