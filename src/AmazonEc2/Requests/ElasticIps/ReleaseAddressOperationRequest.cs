using AmazonEc2.Models;

namespace AmazonEc2.Requests.ElasticIps;

/// <summary>
/// The inputs of the ReleaseAddress operation.
/// </summary>
public sealed record ReleaseAddressOperationRequest
{
    public required ActionReleaseAddressRequest Body { get; init; }
}
