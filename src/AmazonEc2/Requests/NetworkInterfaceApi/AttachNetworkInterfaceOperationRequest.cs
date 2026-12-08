using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfaceApi;

/// <summary>
/// The inputs of the AttachNetworkInterface operation.
/// </summary>
public sealed record AttachNetworkInterfaceOperationRequest
{
    public required ActionAttachNetworkInterfaceRequest Body { get; init; }
}
