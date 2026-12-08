using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the GetIpamDiscoveredAccounts operation.
/// </summary>
public sealed record GetIpamDiscoveredAccountsOperationRequest
{
    public required ActionGetIpamDiscoveredAccountsRequest Body { get; init; }
}
