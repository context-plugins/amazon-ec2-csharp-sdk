<!-- Generated file — do not edit; regenerated with the SDK. -->

# RouteServerApi — operations

Accessor: `client.RouteServerApi` · Source: `src/AmazonEc2/Api/RouteServerApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateRouteServer

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateRouteServer(AssociateRouteServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AssociateRouteServerOperationRequest` | `src/AmazonEc2/Requests/RouteServerApi/AssociateRouteServerOperationRequest.cs` |
| `ActionAssociateRouteServerRequest` | `src/AmazonEc2/Models/ActionAssociateRouteServerRequest.cs` |

### CreateRouteServer

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRouteServer(CreateRouteServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRouteServerOperationRequest` | `src/AmazonEc2/Requests/RouteServerApi/CreateRouteServerOperationRequest.cs` |
| `ActionCreateRouteServerRequest` | `src/AmazonEc2/Models/ActionCreateRouteServerRequest.cs` |

### DeleteRouteServer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRouteServer(DeleteRouteServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRouteServerOperationRequest` | `src/AmazonEc2/Requests/RouteServerApi/DeleteRouteServerOperationRequest.cs` |
| `ActionDeleteRouteServerRequest` | `src/AmazonEc2/Models/ActionDeleteRouteServerRequest.cs` |

### DescribeRouteServers

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRouteServers(DescribeRouteServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeRouteServersOperationRequest` | `src/AmazonEc2/Requests/RouteServerApi/DescribeRouteServersOperationRequest.cs` |
| `ActionDescribeRouteServersRequest` | `src/AmazonEc2/Models/ActionDescribeRouteServersRequest.cs` |

### DisassociateRouteServer

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateRouteServer(DisassociateRouteServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisassociateRouteServerOperationRequest` | `src/AmazonEc2/Requests/RouteServerApi/DisassociateRouteServerOperationRequest.cs` |
| `ActionDisassociateRouteServerRequest` | `src/AmazonEc2/Models/ActionDisassociateRouteServerRequest.cs` |

### ModifyRouteServer

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyRouteServer(ModifyRouteServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyRouteServerOperationRequest` | `src/AmazonEc2/Requests/RouteServerApi/ModifyRouteServerOperationRequest.cs` |
| `ActionModifyRouteServerRequest` | `src/AmazonEc2/Models/ActionModifyRouteServerRequest.cs` |

