<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClientVpnEndpointApi — operations

Accessor: `client.ClientVpnEndpointApi` · Source: `src/AmazonEc2/Api/ClientVpnEndpointApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateClientVpnEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateClientVpnEndpoint(CreateClientVpnEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateClientVpnEndpointOperationRequest` | `src/AmazonEc2/Requests/ClientVpnEndpointApi/CreateClientVpnEndpointOperationRequest.cs` |
| `ActionCreateClientVpnEndpointRequest` | `src/AmazonEc2/Models/ActionCreateClientVpnEndpointRequest.cs` |

### DeleteClientVpnEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteClientVpnEndpoint(DeleteClientVpnEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteClientVpnEndpointOperationRequest` | `src/AmazonEc2/Requests/ClientVpnEndpointApi/DeleteClientVpnEndpointOperationRequest.cs` |
| `ActionDeleteClientVpnEndpointRequest` | `src/AmazonEc2/Models/ActionDeleteClientVpnEndpointRequest.cs` |

### DescribeClientVpnEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClientVpnEndpoints(DescribeClientVpnEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeClientVpnEndpointsOperationRequest` | `src/AmazonEc2/Requests/ClientVpnEndpointApi/DescribeClientVpnEndpointsOperationRequest.cs` |
| `ActionDescribeClientVpnEndpointsRequest` | `src/AmazonEc2/Models/ActionDescribeClientVpnEndpointsRequest.cs` |

### ModifyClientVpnEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyClientVpnEndpoint(ModifyClientVpnEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyClientVpnEndpointOperationRequest` | `src/AmazonEc2/Requests/ClientVpnEndpointApi/ModifyClientVpnEndpointOperationRequest.cs` |
| `ActionModifyClientVpnEndpointRequest` | `src/AmazonEc2/Models/ActionModifyClientVpnEndpointRequest.cs` |

