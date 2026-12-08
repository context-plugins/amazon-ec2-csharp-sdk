using AmazonEc2.Models;

namespace AmazonEc2.Requests.SecondaryNetworkApi;

/// <summary>
/// The inputs of the DeleteSecondaryNetwork operation.
/// </summary>
public sealed record DeleteSecondaryNetworkOperationRequest
{
    public required ActionDeleteSecondaryNetworkRequest Body { get; init; }
}
