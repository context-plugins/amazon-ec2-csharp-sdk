<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClientVpnEndpointAuthorizationPolicy — operations

Accessor: `client.ClientVpnEndpointAuthorizationPolicy` · Source: `src/AmazonEc2/Api/ClientVpnEndpointAuthorizationPolicy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteClientVpnEndpointAuthorizationPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteClientVpnEndpointAuthorizationPolicy(DeleteClientVpnEndpointAuthorizationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteClientVpnEndpointAuthorizationPolicyOperationRequest` | `src/AmazonEc2/Requests/ClientVpnEndpointAuthorizationPolicy/DeleteClientVpnEndpointAuthorizationPolicyOperationRequest.cs` |
| `ActionDeleteClientVpnEndpointAuthorizationPolicyRequest` | `src/AmazonEc2/Models/ActionDeleteClientVpnEndpointAuthorizationPolicyRequest.cs` |

### GetClientVpnEndpointAuthorizationPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetClientVpnEndpointAuthorizationPolicy(GetClientVpnEndpointAuthorizationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetClientVpnEndpointAuthorizationPolicyOperationRequest` | `src/AmazonEc2/Requests/ClientVpnEndpointAuthorizationPolicy/GetClientVpnEndpointAuthorizationPolicyOperationRequest.cs` |
| `ActionGetClientVpnEndpointAuthorizationPolicyRequest` | `src/AmazonEc2/Models/ActionGetClientVpnEndpointAuthorizationPolicyRequest.cs` |

### ModifyClientVpnEndpointAuthorizationPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyClientVpnEndpointAuthorizationPolicy(ModifyClientVpnEndpointAuthorizationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyClientVpnEndpointAuthorizationPolicyOperationRequest` | `src/AmazonEc2/Requests/ClientVpnEndpointAuthorizationPolicy/ModifyClientVpnEndpointAuthorizationPolicyOperationRequest.cs` |
| `ActionModifyClientVpnEndpointAuthorizationPolicyRequest` | `src/AmazonEc2/Models/ActionModifyClientVpnEndpointAuthorizationPolicyRequest.cs` |

