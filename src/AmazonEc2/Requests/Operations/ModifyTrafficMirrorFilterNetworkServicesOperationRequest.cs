using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ModifyTrafficMirrorFilterNetworkServices operation.
/// </summary>
public sealed record ModifyTrafficMirrorFilterNetworkServicesOperationRequest
{
    public required ActionModifyTrafficMirrorFilterNetworkServicesRequest Body { get; init; }
}
