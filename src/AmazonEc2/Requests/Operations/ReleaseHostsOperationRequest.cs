using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReleaseHosts operation.
/// </summary>
public sealed record ReleaseHostsOperationRequest
{
    public required ActionReleaseHostsRequest Body { get; init; }
}
