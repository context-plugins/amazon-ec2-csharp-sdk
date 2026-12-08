using AmazonEc2.Models;

namespace AmazonEc2.Requests.InstanceEventNotificationAttribute;

/// <summary>
/// The inputs of the DeregisterInstanceEventNotificationAttributes operation.
/// </summary>
public sealed record DeregisterInstanceEventNotificationAttributesOperationRequest
{
    public required ActionDeregisterInstanceEventNotificationAttributesRequest Body { get; init; }
}
