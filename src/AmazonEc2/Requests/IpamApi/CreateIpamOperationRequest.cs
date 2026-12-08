using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamApi;

/// <summary>
/// The inputs of the CreateIpam operation.
/// </summary>
public sealed record CreateIpamOperationRequest
{
    public required ActionCreateIpamRequest Body { get; init; }
}
