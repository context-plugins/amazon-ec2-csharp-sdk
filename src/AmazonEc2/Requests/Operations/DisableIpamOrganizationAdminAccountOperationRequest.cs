using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DisableIpamOrganizationAdminAccount operation.
/// </summary>
public sealed record DisableIpamOrganizationAdminAccountOperationRequest
{
    public required ActionDisableIpamOrganizationAdminAccountRequest Body { get; init; }
}
