using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSendSshPublicKey>))]
public sealed class XAmzTargetSendSshPublicKey : OpenStringEnum<XAmzTargetSendSshPublicKey>
{
    private XAmzTargetSendSshPublicKey(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSendSshPublicKey Awsec2InstanceConnectServiceSendSshPublicKey = new(
        "AWSEC2InstanceConnectService.SendSSHPublicKey");

    public TResult Match<TResult>(Func<TResult> onAwsec2InstanceConnectServiceSendSshPublicKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Awsec2InstanceConnectServiceSendSshPublicKey => onAwsec2InstanceConnectServiceSendSshPublicKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsec2InstanceConnectServiceSendSshPublicKey, Action<string> otherwise)
    {
        if (this == Awsec2InstanceConnectServiceSendSshPublicKey) onAwsec2InstanceConnectServiceSendSshPublicKey();
        else otherwise(Value);
    }
}
