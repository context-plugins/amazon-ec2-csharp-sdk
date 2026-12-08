using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetImageBlockPublicAccessState operation.
/// </summary>
public sealed record GetImageBlockPublicAccessStateOperationRequest
{
    public required ActionGetImageBlockPublicAccessStateRequest Body { get; init; }
}
