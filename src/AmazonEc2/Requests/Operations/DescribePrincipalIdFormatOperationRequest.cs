using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the DescribePrincipalIdFormat operation.
/// </summary>
public sealed record DescribePrincipalIdFormatOperationRequest
{
    public required ActionDescribePrincipalIdFormatRequest Body { get; init; }
}
