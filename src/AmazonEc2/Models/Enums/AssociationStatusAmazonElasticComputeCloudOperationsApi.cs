using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The association status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AssociationStatusAmazonElasticComputeCloudOperationsApi>))]
public sealed class AssociationStatusAmazonElasticComputeCloudOperationsApi : OpenStringEnum<AssociationStatusAmazonElasticComputeCloudOperationsApi>
{
    private AssociationStatusAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly AssociationStatusAmazonElasticComputeCloudOperationsApi Associated = new("associated");

    public static readonly AssociationStatusAmazonElasticComputeCloudOperationsApi Disassociated = new("disassociated");

    public TResult Match<TResult>(Func<TResult> onAssociated,
        Func<TResult> onDisassociated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Associated => onAssociated(),
            _ when this == Disassociated => onDisassociated(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssociated, Action onDisassociated, Action<string> otherwise)
    {
        if (this == Associated) onAssociated();
        else if (this == Disassociated) onDisassociated();
        else otherwise(Value);
    }
}
