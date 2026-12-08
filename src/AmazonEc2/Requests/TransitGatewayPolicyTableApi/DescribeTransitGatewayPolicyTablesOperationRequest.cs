using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayPolicyTableApi;

/// <summary>
/// The inputs of the DescribeTransitGatewayPolicyTables operation.
/// </summary>
public sealed record DescribeTransitGatewayPolicyTablesOperationRequest
{
    public required ActionDescribeTransitGatewayPolicyTablesRequest Body { get; init; }
}
