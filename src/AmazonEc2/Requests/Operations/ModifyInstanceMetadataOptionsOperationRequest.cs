using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyInstanceMetadataOptions operation.
/// </summary>
public sealed record ModifyInstanceMetadataOptionsOperationRequest
{
    public required ActionModifyInstanceMetadataOptionsRequest Body { get; init; }
}
