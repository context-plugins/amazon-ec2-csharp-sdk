using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the BundleInstance operation.
/// </summary>
public sealed record BundleInstanceOperationRequest
{
    public required ActionBundleInstanceRequest Body { get; init; }
}
