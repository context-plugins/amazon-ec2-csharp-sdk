using AmazonEc2.Models;

namespace AmazonEc2.Requests.IpamExternalResourceVerificationTokenApi;

/// <summary>
/// The inputs of the DeleteIpamExternalResourceVerificationToken operation.
/// </summary>
public sealed record DeleteIpamExternalResourceVerificationTokenOperationRequest
{
    public required ActionDeleteIpamExternalResourceVerificationTokenRequest Body { get; init; }
}
