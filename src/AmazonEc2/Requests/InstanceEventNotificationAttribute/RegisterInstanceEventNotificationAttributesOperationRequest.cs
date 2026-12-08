using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceEventNotificationAttribute;

/// <summary>
/// The inputs of the RegisterInstanceEventNotificationAttributes operation.
/// </summary>
public sealed record RegisterInstanceEventNotificationAttributesOperationRequest
{
    public required ActionRegisterInstanceEventNotificationAttributesRequest Body { get; init; }
}
