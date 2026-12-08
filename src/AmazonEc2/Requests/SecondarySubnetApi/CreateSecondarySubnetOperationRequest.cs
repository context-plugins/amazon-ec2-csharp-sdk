using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecondarySubnetApi;

/// <summary>
/// The inputs of the CreateSecondarySubnet operation.
/// </summary>
public sealed record CreateSecondarySubnetOperationRequest
{
    public required ActionCreateSecondarySubnetRequest Body { get; init; }
}
