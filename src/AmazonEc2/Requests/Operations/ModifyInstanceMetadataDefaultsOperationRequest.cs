using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyInstanceMetadataDefaults operation.
/// </summary>
public sealed record ModifyInstanceMetadataDefaultsOperationRequest
{
    public required ActionModifyInstanceMetadataDefaultsRequest Body { get; init; }
}
