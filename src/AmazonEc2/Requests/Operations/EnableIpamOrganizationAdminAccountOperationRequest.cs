using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the EnableIpamOrganizationAdminAccount operation.
/// </summary>
public sealed record EnableIpamOrganizationAdminAccountOperationRequest
{
    public required ActionEnableIpamOrganizationAdminAccountRequest Body { get; init; }
}
