<!-- Generated file — do not edit; regenerated with the SDK. -->

# RouteTableApi — operations

Accessor: `client.RouteTableApi` · Source: `src/AmazonEc2/Api/RouteTableApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateRouteTable

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateRouteTable(AssociateRouteTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AssociateRouteTableOperationRequest` | `src/AmazonEc2/Requests/RouteTableApi/AssociateRouteTableOperationRequest.cs` |
| `ActionAssociateRouteTableRequest` | `src/AmazonEc2/Models/ActionAssociateRouteTableRequest.cs` |

### CreateRouteTable

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRouteTable(CreateRouteTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateRouteTableOperationRequest` | `src/AmazonEc2/Requests/RouteTableApi/CreateRouteTableOperationRequest.cs` |
| `ActionCreateRouteTableRequest` | `src/AmazonEc2/Models/ActionCreateRouteTableRequest.cs` |

### DeleteRouteTable

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRouteTable(DeleteRouteTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteRouteTableOperationRequest` | `src/AmazonEc2/Requests/RouteTableApi/DeleteRouteTableOperationRequest.cs` |
| `ActionDeleteRouteTableRequest` | `src/AmazonEc2/Models/ActionDeleteRouteTableRequest.cs` |

### DescribeRouteTables

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRouteTables(DescribeRouteTablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeRouteTablesOperationRequest` | `src/AmazonEc2/Requests/RouteTableApi/DescribeRouteTablesOperationRequest.cs` |
| `ActionDescribeRouteTablesRequest` | `src/AmazonEc2/Models/ActionDescribeRouteTablesRequest.cs` |

### DisassociateRouteTable

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateRouteTable(DisassociateRouteTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisassociateRouteTableOperationRequest` | `src/AmazonEc2/Requests/RouteTableApi/DisassociateRouteTableOperationRequest.cs` |
| `ActionDisassociateRouteTableRequest` | `src/AmazonEc2/Models/ActionDisassociateRouteTableRequest.cs` |

