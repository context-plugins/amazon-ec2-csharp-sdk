using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the UpdateCapacityManagerOrganizationsAccess operation.
/// </summary>
public sealed record UpdateCapacityManagerOrganizationsAccessOperationRequest
{
    public required ActionUpdateCapacityManagerOrganizationsAccessRequest Body { get; init; }
}
