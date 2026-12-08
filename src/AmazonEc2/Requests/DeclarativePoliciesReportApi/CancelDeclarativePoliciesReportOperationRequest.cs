using AmazonEc2.Models;

namespace AmazonEc2.Requests.DeclarativePoliciesReportApi;

/// <summary>
/// The inputs of the CancelDeclarativePoliciesReport operation.
/// </summary>
public sealed record CancelDeclarativePoliciesReportOperationRequest
{
    public required ActionCancelDeclarativePoliciesReportRequest Body { get; init; }
}
