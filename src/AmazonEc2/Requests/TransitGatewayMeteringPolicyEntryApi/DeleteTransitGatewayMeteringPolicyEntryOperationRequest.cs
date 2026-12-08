using AmazonEc2.Models;

namespace AmazonEc2.Requests.TransitGatewayMeteringPolicyEntryApi;

/// <summary>
/// The inputs of the DeleteTransitGatewayMeteringPolicyEntry operation.
/// </summary>
public sealed record DeleteTransitGatewayMeteringPolicyEntryOperationRequest
{
    public required ActionDeleteTransitGatewayMeteringPolicyEntryRequest Body { get; init; }
}
