<!-- Generated file — do not edit; regenerated with the SDK. -->

# RouteServerEndpointApi — operations

Accessor: `client.RouteServerEndpointApi` · Source: `src/AmazonEc2/Api/RouteServerEndpointApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRouteServerEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRouteServerEndpoint(CreateRouteServerEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRouteServerEndpointOperationRequest` | `src/AmazonEc2/Requests/RouteServerEndpointApi/CreateRouteServerEndpointOperationRequest.cs` |
| `ActionCreateRouteServerEndpointRequest` | `src/AmazonEc2/Models/ActionCreateRouteServerEndpointRequest.cs` |

### DeleteRouteServerEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRouteServerEndpoint(DeleteRouteServerEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRouteServerEndpointOperationRequest` | `src/AmazonEc2/Requests/RouteServerEndpointApi/DeleteRouteServerEndpointOperationRequest.cs` |
| `ActionDeleteRouteServerEndpointRequest` | `src/AmazonEc2/Models/ActionDeleteRouteServerEndpointRequest.cs` |

### DescribeRouteServerEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRouteServerEndpoints(DescribeRouteServerEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeRouteServerEndpointsOperationRequest` | `src/AmazonEc2/Requests/RouteServerEndpointApi/DescribeRouteServerEndpointsOperationRequest.cs` |
| `ActionDescribeRouteServerEndpointsRequest` | `src/AmazonEc2/Models/ActionDescribeRouteServerEndpointsRequest.cs` |

