using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfaceApi;

/// <summary>
/// The inputs of the DetachNetworkInterface operation.
/// </summary>
public sealed record DetachNetworkInterfaceOperationRequest
{
    public required ActionDetachNetworkInterfaceRequest Body { get; init; }
}
