using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RemoveNetworkService>))]
public sealed class RemoveNetworkService : OpenStringEnum<RemoveNetworkService>
{
    private RemoveNetworkService(string value) : base(value)
    {
    }

    public static readonly RemoveNetworkService AmazonDns = new("amazon-dns");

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
