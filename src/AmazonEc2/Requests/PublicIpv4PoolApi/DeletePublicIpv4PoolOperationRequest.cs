using AmazonEc2.Models;

namespace AmazonEc2.Requests.PublicIpv4PoolApi;

/// <summary>
/// The inputs of the DeletePublicIpv4Pool operation.
/// </summary>
public sealed record DeletePublicIpv4PoolOperationRequest
{
    public required ActionDeletePublicIpv4PoolRequest Body { get; init; }
}
