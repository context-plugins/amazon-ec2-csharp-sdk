using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribeSecondaryInterfaces operation.
/// </summary>
public sealed record DescribeSecondaryInterfacesOperationRequest
{
    public required ActionDescribeSecondaryInterfacesRequest Body { get; init; }
}
