using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetInstanceTpmEkPub operation.
/// </summary>
public sealed record GetInstanceTpmEkPubOperationRequest
{
    public required ActionGetInstanceTpmEkPubRequest Body { get; init; }
}
