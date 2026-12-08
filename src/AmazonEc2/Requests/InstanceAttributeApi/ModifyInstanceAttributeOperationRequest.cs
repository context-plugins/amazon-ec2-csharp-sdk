using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceAttributeApi;

/// <summary>
/// The inputs of the ModifyInstanceAttribute operation.
/// </summary>
public sealed record ModifyInstanceAttributeOperationRequest
{
    public required ActionModifyInstanceAttributeRequest Body { get; init; }
}
