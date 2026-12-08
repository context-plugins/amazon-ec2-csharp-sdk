using AmazonEc2.Models;

namespace AmazonEc2.Requests.TagApi;

/// <summary>
/// The inputs of the DeleteTags operation.
/// </summary>
public sealed record DeleteTagsOperationRequest
{
    public required ActionDeleteTagsRequest Body { get; init; }
}
