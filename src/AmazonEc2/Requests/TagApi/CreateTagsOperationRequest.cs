using AmazonEc2.Models;

namespace AmazonEc2.Requests.TagApi;

/// <summary>
/// The inputs of the CreateTags operation.
/// </summary>
public sealed record CreateTagsOperationRequest
{
    public required ActionCreateTagsRequest Body { get; init; }
}
