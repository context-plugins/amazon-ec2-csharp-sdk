using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The result code from the snapshot deletion attempt. Possible values: success - The snapshot was successfully deleted. skipped - The snapshot was not deleted because it's associated with other AMIs. missing-permissions - The snapshot was not deleted because the role lacks DeleteSnapshot permissions. For more information, see How Amazon EBS works with IAM. internal-error - The snapshot was not deleted due to a server error. client-error - The snapshot was not deleted due to a client configuration error. For details about an error, check the DeleteSnapshot event in the CloudTrail event history. F
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReturnCode>))]
public sealed class ReturnCode : OpenStringEnum<ReturnCode>
{
    private ReturnCode(string value) : base(value)
    {
    }

    public static readonly ReturnCode Success = new("success");

    public static readonly ReturnCode Skipped = new("skipped");

    public static readonly ReturnCode MissingPermissions = new("missing-permissions");

    public static readonly ReturnCode InternalError = new("internal-error");

    public static readonly ReturnCode ClientError = new("client-error");

    public TResult Match<TResult>(Func<TResult> onSuccess,
        Func<TResult> onSkipped,
        Func<TResult> onMissingPermissions,
        Func<TResult> onInternalError,
        Func<TResult> onClientError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Skipped => onSkipped(),
            _ when this == MissingPermissions => onMissingPermissions(),
            _ when this == InternalError => onInternalError(),
            _ when this == ClientError => onClientError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess,
        Action onSkipped,
        Action onMissingPermissions,
        Action onInternalError,
        Action onClientError,
        Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Skipped) onSkipped();
        else if (this == MissingPermissions) onMissingPermissions();
        else if (this == InternalError) onInternalError();
        else if (this == ClientError) onClientError();
        else otherwise(Value);
    }
}
