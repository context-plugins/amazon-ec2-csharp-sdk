using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<NetworkService>))]
public sealed class NetworkService : OpenStringEnum<NetworkService>
{
    private NetworkService(string value) : base(value)
    {
    }

    public static readonly NetworkService AmazonDns = new("amazon-dns");

    public TResult Match<TResult>(Func<TResult> onAmazonDns, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDns => onAmazonDns(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDns, Action<string> otherwise)
    {
        if (this == AmazonDns) onAmazonDns();
        else otherwise(Value);
    }
}
