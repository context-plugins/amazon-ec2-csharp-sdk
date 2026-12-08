using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfaceApi;

/// <summary>
/// The inputs of the DescribeNetworkInterfaces operation.
/// </summary>
public sealed record DescribeNetworkInterfacesOperationRequest
{
    public required ActionDescribeNetworkInterfacesRequest Body { get; init; }
}
