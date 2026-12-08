using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamApi;

/// <summary>
/// The inputs of the DeleteIpam operation.
/// </summary>
public sealed record DeleteIpamOperationRequest
{
    public required ActionDeleteIpamRequest Body { get; init; }
}
