using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamPoolApi;

/// <summary>
/// The inputs of the CreateIpamPool operation.
/// </summary>
public sealed record CreateIpamPoolOperationRequest
{
    public required ActionCreateIpamPoolRequest Body { get; init; }
}
