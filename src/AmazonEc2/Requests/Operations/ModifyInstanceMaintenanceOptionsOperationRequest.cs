using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyInstanceMaintenanceOptions operation.
/// </summary>
public sealed record ModifyInstanceMaintenanceOptionsOperationRequest
{
    public required ActionModifyInstanceMaintenanceOptionsRequest Body { get; init; }
}
