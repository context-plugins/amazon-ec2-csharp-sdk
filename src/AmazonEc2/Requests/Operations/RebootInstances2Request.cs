using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the RebootInstances2 operation.
/// </summary>
public sealed record RebootInstances2Request
{
    public required ActionRebootInstancesRequest Body { get; init; }
}
