using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetImageAncestry operation.
/// </summary>
public sealed record GetImageAncestryOperationRequest
{
    public required ActionGetImageAncestryRequest Body { get; init; }
}
