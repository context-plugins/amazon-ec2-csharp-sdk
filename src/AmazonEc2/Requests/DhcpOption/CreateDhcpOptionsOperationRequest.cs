using AmazonEc2.Models;

namespace AmazonEc2.Requests.DhcpOption;

/// <summary>
/// The inputs of the CreateDhcpOptions operation.
/// </summary>
public sealed record CreateDhcpOptionsOperationRequest
{
    public required ActionCreateDhcpOptionsRequest Body { get; init; }
}
