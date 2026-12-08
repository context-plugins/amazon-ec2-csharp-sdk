using AmazonEc2.Models;

namespace AmazonEc2.Requests.NetworkInterfaceAttribute;

/// <summary>
/// The inputs of the DescribeNetworkInterfaceAttribute operation.
/// </summary>
public sealed record DescribeNetworkInterfaceAttributeOperationRequest
{
    public required ActionDescribeNetworkInterfaceAttributeRequest Body { get; init; }
}
