<!-- Generated file — do not edit; regenerated with the SDK. -->

# NetworkInterfaceApi — operations

Accessor: `client.NetworkInterfaceApi` · Source: `src/AmazonEc2/Api/NetworkInterfaceApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachNetworkInterface

- **Auth**: `options.Sigv4`
- **Signature**: `AttachNetworkInterface(AttachNetworkInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AttachNetworkInterfaceOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfaceApi/AttachNetworkInterfaceOperationRequest.cs` |
| `ActionAttachNetworkInterfaceRequest` | `src/AmazonEc2/Models/ActionAttachNetworkInterfaceRequest.cs` |

### CreateNetworkInterface

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNetworkInterface(CreateNetworkInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNetworkInterfaceOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfaceApi/CreateNetworkInterfaceOperationRequest.cs` |
| `ActionCreateNetworkInterfaceRequest` | `src/AmazonEc2/Models/ActionCreateNetworkInterfaceRequest.cs` |

### DeleteNetworkInterface

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNetworkInterface(DeleteNetworkInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteNetworkInterfaceOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfaceApi/DeleteNetworkInterfaceOperationRequest.cs` |
| `ActionDeleteNetworkInterfaceRequest` | `src/AmazonEc2/Models/ActionDeleteNetworkInterfaceRequest.cs` |

### DescribeNetworkInterfaces

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeNetworkInterfaces(DescribeNetworkInterfacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeNetworkInterfacesOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfaceApi/DescribeNetworkInterfacesOperationRequest.cs` |
| `ActionDescribeNetworkInterfacesRequest` | `src/AmazonEc2/Models/ActionDescribeNetworkInterfacesRequest.cs` |

### DetachNetworkInterface

- **Auth**: `options.Sigv4`
- **Signature**: `DetachNetworkInterface(DetachNetworkInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DetachNetworkInterfaceOperationRequest` | `src/AmazonEc2/Requests/NetworkInterfaceApi/DetachNetworkInterfaceOperationRequest.cs` |
| `ActionDetachNetworkInterfaceRequest` | `src/AmazonEc2/Models/ActionDetachNetworkInterfaceRequest.cs` |

