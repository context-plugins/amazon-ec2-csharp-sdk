using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ReleaseAddress2 operation.
/// </summary>
public sealed record ReleaseAddress2Request
{
    public required ActionReleaseAddressRequest Body { get; init; }
}
