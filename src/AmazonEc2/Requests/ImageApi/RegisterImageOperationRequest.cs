using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageApi;

/// <summary>
/// The inputs of the RegisterImage operation.
/// </summary>
public sealed record RegisterImageOperationRequest
{
    public required ActionRegisterImageRequest Body { get; init; }
}
