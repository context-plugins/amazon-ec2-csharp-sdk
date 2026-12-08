<!-- Generated file — do not edit; regenerated with the SDK. -->

# NetworkInterfacePermissionApi — operations

Accessor: `client.NetworkInterfacePermissionApi` · Source: `src/AmazonEc2/Api/NetworkInterfacePermissionApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNetworkInterfacePermission

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNetworkInterfacePermission(CreateNetworkInterfacePermissionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNetworkInterfacePermissionOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfacePermissionApi/CreateNetworkInterfacePermissionOperationRequest.cs` |
| `ActionCreateNetworkInterfacePermissionRequest` | `src/AmazonEc2/Models/ActionCreateNetworkInterfacePermissionRequest.cs` |

### DeleteNetworkInterfacePermission

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNetworkInterfacePermission(DeleteNetworkInterfacePermissionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteNetworkInterfacePermissionOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfacePermissionApi/DeleteNetworkInterfacePermissionOperationRequest.cs` |
| `ActionDeleteNetworkInterfacePermissionRequest` | `src/AmazonEc2/Models/ActionDeleteNetworkInterfacePermissionRequest.cs` |

### DescribeNetworkInterfacePermissions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeNetworkInterfacePermissions(DescribeNetworkInterfacePermissionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeNetworkInterfacePermissionsOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfacePermissionApi/DescribeNetworkInterfacePermissionsOperationRequest.cs` |
| `ActionDescribeNetworkInterfacePermissionsRequest` | `src/AmazonEc2/Models/ActionDescribeNetworkInterfacePermissionsRequest.cs` |

