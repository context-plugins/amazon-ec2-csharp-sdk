using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the AdvertiseByoipCidr operation.
/// </summary>
public sealed record AdvertiseByoipCidrOperationRequest
{
    public required ActionAdvertiseByoipCidrRequest Body { get; init; }
}
