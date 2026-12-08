using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamExternalResourceVerificationTokenApi;

/// <summary>
/// The inputs of the CreateIpamExternalResourceVerificationToken operation.
/// </summary>
public sealed record CreateIpamExternalResourceVerificationTokenOperationRequest
{
    public required ActionCreateIpamExternalResourceVerificationTokenRequest Body { get; init; }
}
