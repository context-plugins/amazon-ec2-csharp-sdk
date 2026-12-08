using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetDeclarativePoliciesReportSummary operation.
/// </summary>
public sealed record GetDeclarativePoliciesReportSummaryOperationRequest
{
    public required ActionGetDeclarativePoliciesReportSummaryRequest Body { get; init; }
}
