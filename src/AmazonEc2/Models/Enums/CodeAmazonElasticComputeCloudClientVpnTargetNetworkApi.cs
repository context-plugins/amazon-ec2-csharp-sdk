using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the target network association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticComputeCloudClientVpnTargetNetworkApi>))]
public sealed class CodeAmazonElasticComputeCloudClientVpnTargetNetworkApi : OpenStringEnum<CodeAmazonElasticComputeCloudClientVpnTargetNetworkApi>
{
    private CodeAmazonElasticComputeCloudClientVpnTargetNetworkApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticComputeCloudClientVpnTargetNetworkApi Associating = new("associating");

    public static readonly CodeAmazonElasticComputeCloudClientVpnTargetNetworkApi Associated = new("associated");

    public static readonly CodeAmazonElasticComputeCloudClientVpnTargetNetworkApi AssociationFailed = new(
        "association-failed");

    public static readonly CodeAmazonElasticComputeCloudClientVpnTargetNetworkApi Disassociating = new(
        "disassociating");

    public static readonly CodeAmazonElasticComputeCloudClientVpnTargetNetworkApi Disassociated = new("disassociated");

    public TResult Match<TResult>(Func<TResult> onAssociating,
        Func<TResult> onAssociated,
        Func<TResult> onAssociationFailed,
        Func<TResult> onDisassociating,
        Func<TResult> onDisassociated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associating => onAssociating(),
            _ when this == Associated => onAssociated(),
            _ when this == AssociationFailed => onAssociationFailed(),
            _ when this == Disassociating => onDisassociating(),
            _ when this == Disassociated => onDisassociated(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociating,
        Action onAssociated,
        Action onAssociationFailed,
        Action onDisassociating,
        Action onDisassociated,
        Action<string> otherwise)
    {
        if (this == Associating) onAssociating();
        else if (this == Associated) onAssociated();
        else if (this == AssociationFailed) onAssociationFailed();
        else if (this == Disassociating) onDisassociating();
        else if (this == Disassociated) onDisassociated();
        else otherwise(Value);
    }
}
