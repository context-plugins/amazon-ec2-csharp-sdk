using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfaceApi;

/// <summary>
/// The inputs of the CreateNetworkInterface operation.
/// </summary>
public sealed record CreateNetworkInterfaceOperationRequest
{
    public required ActionCreateNetworkInterfaceRequest Body { get; init; }
}
