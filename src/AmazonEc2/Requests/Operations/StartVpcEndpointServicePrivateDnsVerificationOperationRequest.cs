using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the StartVpcEndpointServicePrivateDnsVerification operation.
/// </summary>
public sealed record StartVpcEndpointServicePrivateDnsVerificationOperationRequest
{
    public required ActionStartVpcEndpointServicePrivateDnsVerificationRequest Body { get; init; }
}
