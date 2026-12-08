using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMulticastDomainApi;

/// <summary>
/// The inputs of the DescribeTransitGatewayMulticastDomains operation.
/// </summary>
public sealed record DescribeTransitGatewayMulticastDomainsOperationRequest
{
    public required ActionDescribeTransitGatewayMulticastDomainsRequest Body { get; init; }
}
