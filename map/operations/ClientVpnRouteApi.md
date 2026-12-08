<!-- Generated file — do not edit; regenerated with the SDK. -->

# ClientVpnRouteApi — operations

Accessor: `client.ClientVpnRouteApi` · Source: `src/AmazonEc2/Api/ClientVpnRouteApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateClientVpnRoute

- **Auth**: `options.Sigv4`
- **Signature**: `CreateClientVpnRoute(CreateClientVpnRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateClientVpnRouteOperationRequest` | `src/AmazonEc2/Requests/ClientVpnRouteApi/CreateClientVpnRouteOperationRequest.cs` |
| `ActionCreateClientVpnRouteRequest` | `src/AmazonEc2/Models/ActionCreateClientVpnRouteRequest.cs` |

### DeleteClientVpnRoute

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteClientVpnRoute(DeleteClientVpnRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteClientVpnRouteOperationRequest` | `src/AmazonEc2/Requests/ClientVpnRouteApi/DeleteClientVpnRouteOperationRequest.cs` |
| `ActionDeleteClientVpnRouteRequest` | `src/AmazonEc2/Models/ActionDeleteClientVpnRouteRequest.cs` |

### DescribeClientVpnRoutes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeClientVpnRoutes(DescribeClientVpnRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeClientVpnRoutesOperationRequest` | `src/AmazonEc2/Requests/ClientVpnRouteApi/DescribeClientVpnRoutesOperationRequest.cs` |
| `ActionDescribeClientVpnRoutesRequest` | `src/AmazonEc2/Models/ActionDescribeClientVpnRoutesRequest.cs` |

