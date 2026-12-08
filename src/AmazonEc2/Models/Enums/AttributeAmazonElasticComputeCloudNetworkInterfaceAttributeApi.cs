using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The attribute of the network interface. This parameter is required.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeAmazonElasticComputeCloudNetworkInterfaceAttributeApi>))]
public sealed class AttributeAmazonElasticComputeCloudNetworkInterfaceAttributeApi : OpenStringEnum<AttributeAmazonElasticComputeCloudNetworkInterfaceAttributeApi>
{
    private AttributeAmazonElasticComputeCloudNetworkInterfaceAttributeApi(string value) : base(value)
    {
    }

    public static readonly AttributeAmazonElasticComputeCloudNetworkInterfaceAttributeApi Description = new(
        "description");

    public static readonly AttributeAmazonElasticComputeCloudNetworkInterfaceAttributeApi GroupSet = new("groupSet");

    public static readonly AttributeAmazonElasticComputeCloudNetworkInterfaceAttributeApi SourceDestCheck = new(
        "sourceDestCheck");

    public static readonly AttributeAmazonElasticComputeCloudNetworkInterfaceAttributeApi Attachment = new(
        "attachment");

    public static readonly AttributeAmazonElasticComputeCloudNetworkInterfaceAttributeApi AssociatePublicIpAddress = new(
        "associatePublicIpAddress");

    public TResult Match<TResult>(Func<TResult> onDescription,
        Func<TResult> onGroupSet,
        Func<TResult> onSourceDestCheck,
        Func<TResult> onAttachment,
        Func<TResult> onAssociatePublicIpAddress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Description => onDescription(),
            _ when this == GroupSet => onGroupSet(),
            _ when this == SourceDestCheck => onSourceDestCheck(),
            _ when this == Attachment => onAttachment(),
            _ when this == AssociatePublicIpAddress => onAssociatePublicIpAddress(),
            _ => otherwise(Value)
        };

    public void Match(Action onDescription,
        Action onGroupSet,
        Action onSourceDestCheck,
        Action onAttachment,
        Action onAssociatePublicIpAddress,
        Action<string> otherwise)
    {
        if (this == Description) onDescription();
        else if (this == GroupSet) onGroupSet();
        else if (this == SourceDestCheck) onSourceDestCheck();
        else if (this == Attachment) onAttachment();
        else if (this == AssociatePublicIpAddress) onAssociatePublicIpAddress();
        else otherwise(Value);
    }
}
