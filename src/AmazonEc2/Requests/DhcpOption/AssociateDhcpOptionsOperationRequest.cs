using AmazonEc2.Models;

namespace AmazonEc2.Requests.DhcpOption;

/// <summary>
/// The inputs of the AssociateDhcpOptions operation.
/// </summary>
public sealed record AssociateDhcpOptionsOperationRequest
{
    public required ActionAssociateDhcpOptionsRequest Body { get; init; }
}
