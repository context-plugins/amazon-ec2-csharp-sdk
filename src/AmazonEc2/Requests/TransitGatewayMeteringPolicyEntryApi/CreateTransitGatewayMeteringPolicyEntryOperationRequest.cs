using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMeteringPolicyEntryApi;

/// <summary>
/// The inputs of the CreateTransitGatewayMeteringPolicyEntry operation.
/// </summary>
public sealed record CreateTransitGatewayMeteringPolicyEntryOperationRequest
{
    public required ActionCreateTransitGatewayMeteringPolicyEntryRequest Body { get; init; }
}
