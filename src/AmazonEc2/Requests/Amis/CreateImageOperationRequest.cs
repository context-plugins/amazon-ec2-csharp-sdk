using AmazonEc2.Models;

namespace AmazonEc2.Requests.Amis;

/// <summary>
/// The inputs of the CreateImage operation.
/// </summary>
public sealed record CreateImageOperationRequest
{
    public required ActionCreateImageRequest Body { get; init; }
}
