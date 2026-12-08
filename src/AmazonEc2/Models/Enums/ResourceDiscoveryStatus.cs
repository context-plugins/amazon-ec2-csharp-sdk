using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The resource discovery status. active - Connection or permissions required to read the results of the resource discovery are intact. not-found - Connection or permissions required to read the results of the resource discovery are broken. This may happen if the owner of the resource discovery stopped sharing it or deleted the resource discovery. Verify the resource discovery still exists and the Amazon Web Services RAM resource share is still intact.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceDiscoveryStatus>))]
public sealed class ResourceDiscoveryStatus : OpenStringEnum<ResourceDiscoveryStatus>
{
    private ResourceDiscoveryStatus(string value) : base(value)
    {
    }

    public static readonly ResourceDiscoveryStatus Active = new("active");

    public static readonly ResourceDiscoveryStatus NotFound = new("not-found");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onNotFound, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == NotFound => onNotFound(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onNotFound, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == NotFound) onNotFound();
        else otherwise(Value);
    }
}
