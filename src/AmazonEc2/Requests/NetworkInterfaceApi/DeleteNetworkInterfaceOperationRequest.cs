using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfaceApi;

/// <summary>
/// The inputs of the DeleteNetworkInterface operation.
/// </summary>
public sealed record DeleteNetworkInterfaceOperationRequest
{
    public required ActionDeleteNetworkInterfaceRequest Body { get; init; }
}
