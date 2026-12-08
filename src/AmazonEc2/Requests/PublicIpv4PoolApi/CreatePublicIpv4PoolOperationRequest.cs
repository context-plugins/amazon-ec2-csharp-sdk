using AmazonEc2.Models;

namespace AmazonEc2.Requests.PublicIpv4PoolApi;

/// <summary>
/// The inputs of the CreatePublicIpv4Pool operation.
/// </summary>
public sealed record CreatePublicIpv4PoolOperationRequest
{
    public required ActionCreatePublicIpv4PoolRequest Body { get; init; }
}
