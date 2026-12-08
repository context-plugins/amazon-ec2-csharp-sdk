using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageApi;

/// <summary>
/// The inputs of the CreateImage2 operation.
/// </summary>
public sealed record CreateImage2Request
{
    public required ActionCreateImageRequest Body { get; init; }
}
