using AmazonEc2.Models;

namespace AmazonEc2.Requests.DhcpOption;

/// <summary>
/// The inputs of the DescribeDhcpOptions operation.
/// </summary>
public sealed record DescribeDhcpOptionsOperationRequest
{
    public required ActionDescribeDhcpOptionsRequest Body { get; init; }
}
