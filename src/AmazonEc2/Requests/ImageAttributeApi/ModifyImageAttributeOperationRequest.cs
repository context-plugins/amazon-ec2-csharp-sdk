using AmazonEc2.Models;

namespace AmazonEc2.Requests.ImageAttributeApi;

/// <summary>
/// The inputs of the ModifyImageAttribute operation.
/// </summary>
public sealed record ModifyImageAttributeOperationRequest
{
    public required ActionModifyImageAttributeRequest Body { get; init; }
}
