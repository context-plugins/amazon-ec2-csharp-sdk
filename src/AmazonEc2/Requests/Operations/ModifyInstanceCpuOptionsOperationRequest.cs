using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyInstanceCpuOptions operation.
/// </summary>
public sealed record ModifyInstanceCpuOptionsOperationRequest
{
    public required ActionModifyInstanceCpuOptionsRequest Body { get; init; }
}
