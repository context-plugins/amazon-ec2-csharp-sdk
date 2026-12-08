using AmazonEc2.Models;

namespace AmazonEc2.Requests.DeclarativePoliciesReportApi;

/// <summary>
/// The inputs of the StartDeclarativePoliciesReport operation.
/// </summary>
public sealed record StartDeclarativePoliciesReportOperationRequest
{
    public required ActionStartDeclarativePoliciesReportRequest Body { get; init; }
}
