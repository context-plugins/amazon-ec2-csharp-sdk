using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeServiceLinkVirtualInterfaces operation.
/// </summary>
public sealed record DescribeServiceLinkVirtualInterfacesOperationRequest
{
    public required ActionDescribeServiceLinkVirtualInterfacesRequest Body { get; init; }
}
