<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpnConnectionApi — operations

Accessor: `client.VpnConnectionApi` · Source: `src/AmazonEc2/Api/VpnConnectionApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVpnConnection

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpnConnection(CreateVpnConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVpnConnectionOperationRequest` | `src/AmazonEc2/Requests/VpnConnectionApi/CreateVpnConnectionOperationRequest.cs` |
| `ActionCreateVpnConnectionRequest` | `src/AmazonEc2/Models/ActionCreateVpnConnectionRequest.cs` |

### DeleteVpnConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpnConnection(DeleteVpnConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVpnConnectionOperationRequest` | `src/AmazonEc2/Requests/VpnConnectionApi/DeleteVpnConnectionOperationRequest.cs` |
| `ActionDeleteVpnConnectionRequest` | `src/AmazonEc2/Models/ActionDeleteVpnConnectionRequest.cs` |

### DescribeVpnConnections

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpnConnections(DescribeVpnConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpnConnectionsOperationRequest` | `src/AmazonEc2/Requests/VpnConnectionApi/DescribeVpnConnectionsOperationRequest.cs` |
| `ActionDescribeVpnConnectionsRequest` | `src/AmazonEc2/Models/ActionDescribeVpnConnectionsRequest.cs` |

### ModifyVpnConnection

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyVpnConnection(ModifyVpnConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyVpnConnectionOperationRequest` | `src/AmazonEc2/Requests/VpnConnectionApi/ModifyVpnConnectionOperationRequest.cs` |
| `ActionModifyVpnConnectionRequest` | `src/AmazonEc2/Models/ActionModifyVpnConnectionRequest.cs` |

