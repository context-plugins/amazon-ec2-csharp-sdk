using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether an instance stops or terminates when you initiate shutdown from the instance (using the operating system command for system shutdown). Default: stop
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceInitiatedShutdownBehaviorVariantTfjxcl>))]
public sealed class InstanceInitiatedShutdownBehaviorVariantTfjxcl : OpenStringEnum<InstanceInitiatedShutdownBehaviorVariantTfjxcl>
{
    private InstanceInitiatedShutdownBehaviorVariantTfjxcl(string value) : base(value)
    {
    }

    public static readonly InstanceInitiatedShutdownBehaviorVariantTfjxcl Stop = new("stop");

    public static readonly InstanceInitiatedShutdownBehaviorVariantTfjxcl Terminate = new("terminate");

    public TResult Match<TResult>(Func<TResult> onStop, Func<TResult> onTerminate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Stop => onStop(),
            _ when this == Terminate => onTerminate(),
            _ => otherwise(Value)
        };

    public void Match(Action onStop, Action onTerminate, Action<string> otherwise)
    {
        if (this == Stop) onStop();
        else if (this == Terminate) onTerminate();
        else otherwise(Value);
    }
}
