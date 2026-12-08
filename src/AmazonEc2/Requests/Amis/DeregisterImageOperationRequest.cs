using AmazonEc2.Models;

namespace AmazonEc2.Requests.Amis;

/// <summary>
/// The inputs of the DeregisterImage operation.
/// </summary>
public sealed record DeregisterImageOperationRequest
{
    public required ActionDeregisterImageRequest Body { get; init; }
}
