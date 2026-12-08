using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Client VPN endpoint. Possible states include: pending-associate - The Client VPN endpoint has been created but no target networks have been associated. The Client VPN endpoint cannot accept connections. available - The Client VPN endpoint has been created and a target network has been associated. The Client VPN endpoint can accept connections. deleting - The Client VPN endpoint is being deleted. The Client VPN endpoint cannot accept connections. deleted - The Client VPN endpoint has been deleted. The Client VPN endpoint cannot accept connections. pending - The Client VPN endpo
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeClientVpnEndpointStatus>))]
public sealed class CodeClientVpnEndpointStatus : OpenStringEnum<CodeClientVpnEndpointStatus>
{
    private CodeClientVpnEndpointStatus(string value) : base(value)
    {
    }

    public static readonly CodeClientVpnEndpointStatus PendingAssociate = new("pending-associate");

    public static readonly CodeClientVpnEndpointStatus Available = new("available");

    public static readonly CodeClientVpnEndpointStatus Deleting = new("deleting");

    public static readonly CodeClientVpnEndpointStatus Deleted = new("deleted");

    public static readonly CodeClientVpnEndpointStatus Pending = new("pending");

    public TResult Match<TResult>(Func<TResult> onPendingAssociate,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingAssociate => onPendingAssociate(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingAssociate,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action onPending,
        Action<string> otherwise)
    {
        if (this == PendingAssociate) onPendingAssociate();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
