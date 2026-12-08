using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfaceAttribute;

/// <summary>
/// The inputs of the ResetNetworkInterfaceAttribute operation.
/// </summary>
public sealed record ResetNetworkInterfaceAttributeOperationRequest
{
    public required ActionResetNetworkInterfaceAttributeRequest Body { get; init; }
}
