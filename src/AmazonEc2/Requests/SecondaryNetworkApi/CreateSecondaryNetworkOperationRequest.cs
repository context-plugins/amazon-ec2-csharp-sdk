using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecondaryNetworkApi;

/// <summary>
/// The inputs of the CreateSecondaryNetwork operation.
/// </summary>
public sealed record CreateSecondaryNetworkOperationRequest
{
    public required ActionCreateSecondaryNetworkRequest Body { get; init; }
}
