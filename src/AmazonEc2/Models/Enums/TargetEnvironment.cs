using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The target virtualization environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetEnvironment>))]
public sealed class TargetEnvironment : OpenStringEnum<TargetEnvironment>
{
    private TargetEnvironment(string value) : base(value)
    {
    }

    public static readonly TargetEnvironment Citrix = new("citrix");

    public static readonly TargetEnvironment Vmware = new("vmware");

    public static readonly TargetEnvironment Microsoft = new("microsoft");

    public TResult Match<TResult>(Func<TResult> onCitrix,
        Func<TResult> onVmware,
        Func<TResult> onMicrosoft,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Citrix => onCitrix(),
            _ when this == Vmware => onVmware(),
            _ when this == Microsoft => onMicrosoft(),
            _ => otherwise(Value)
        };

    public void Match(Action onCitrix, Action onVmware, Action onMicrosoft, Action<string> otherwise)
    {
        if (this == Citrix) onCitrix();
        else if (this == Vmware) onVmware();
        else if (this == Microsoft) onMicrosoft();
        else otherwise(Value);
    }
}
