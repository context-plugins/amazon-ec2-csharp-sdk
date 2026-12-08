using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetFlowLogsIntegrationTemplate operation.
/// </summary>
public sealed record GetFlowLogsIntegrationTemplateOperationRequest
{
    public required ActionGetFlowLogsIntegrationTemplateRequest Body { get; init; }
}
