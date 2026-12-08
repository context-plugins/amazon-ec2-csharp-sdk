using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget Awsec2InstanceConnectServiceSendSerialConsoleSshPublicKey = new(
        "AWSEC2InstanceConnectService.SendSerialConsoleSSHPublicKey");

    public TResult Match<TResult>(Func<TResult> onAwsec2InstanceConnectServiceSendSerialConsoleSshPublicKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Awsec2InstanceConnectServiceSendSerialConsoleSshPublicKey => onAwsec2InstanceConnectServiceSendSerialConsoleSshPublicKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsec2InstanceConnectServiceSendSerialConsoleSshPublicKey, Action<string> otherwise)
    {
        if (this ==
            Awsec2InstanceConnectServiceSendSerialConsoleSshPublicKey) onAwsec2InstanceConnectServiceSendSerialConsoleSshPublicKey();
        else otherwise(Value);
    }
}
