using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetInstanceMetadataDefaults operation.
/// </summary>
public sealed record GetInstanceMetadataDefaultsOperationRequest
{
    public required ActionGetInstanceMetadataDefaultsRequest Body { get; init; }
}
