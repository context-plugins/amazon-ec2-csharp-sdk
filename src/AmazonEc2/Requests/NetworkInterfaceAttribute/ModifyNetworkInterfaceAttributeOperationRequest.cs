using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfaceAttribute;

/// <summary>
/// The inputs of the ModifyNetworkInterfaceAttribute operation.
/// </summary>
public sealed record ModifyNetworkInterfaceAttributeOperationRequest
{
    public required ActionModifyNetworkInterfaceAttributeRequest Body { get; init; }
}
