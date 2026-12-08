using AmazonEc2.Models;

namespace AmazonEc2.Requests.Operations;

/// <summary>
/// The inputs of the ValidateSecurityGroupQuotasForInterface operation.
/// </summary>
public sealed record ValidateSecurityGroupQuotasForInterfaceOperationRequest
{
    public required ActionValidateSecurityGroupQuotasForInterfaceRequest Body { get; init; }
}
