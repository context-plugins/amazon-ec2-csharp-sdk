using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageApi;

/// <summary>
/// The inputs of the DeregisterImage2 operation.
/// </summary>
public sealed record DeregisterImage2Request
{
    public required ActionDeregisterImageRequest Body { get; init; }
}
