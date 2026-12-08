using AmazonEc2.Models;

namespace AmazonEc2.Requests.DeclarativePoliciesReportApi;

/// <summary>
/// The inputs of the DescribeDeclarativePoliciesReports operation.
/// </summary>
public sealed record DescribeDeclarativePoliciesReportsOperationRequest
{
    public required ActionDescribeDeclarativePoliciesReportsRequest Body { get; init; }
}
