using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current installation status of the route in the route table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RouteInstallationStatus>))]
public sealed class RouteInstallationStatus : OpenStringEnum<RouteInstallationStatus>
{
    private RouteInstallationStatus(string value) : base(value)
    {
    }

    public static readonly RouteInstallationStatus Installed = new("installed");

    public static readonly RouteInstallationStatus Rejected = new("rejected");

    public TResult Match<TResult>(Func<TResult> onInstalled,
        Func<TResult> onRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Installed => onInstalled(),
            _ when this == Rejected => onRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstalled, Action onRejected, Action<string> otherwise)
    {
        if (this == Installed) onInstalled();
        else if (this == Rejected) onRejected();
        else otherwise(Value);
    }
}
