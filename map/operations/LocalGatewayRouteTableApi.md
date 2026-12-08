<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocalGatewayRouteTableApi — operations

Accessor: `client.LocalGatewayRouteTableApi` · Source: `src/AmazonEc2/Api/LocalGatewayRouteTableApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocalGatewayRouteTable

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocalGatewayRouteTable(CreateLocalGatewayRouteTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateLocalGatewayRouteTableOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayRouteTableApi/CreateLocalGatewayRouteTableOperationRequest.cs` |
| `ActionCreateLocalGatewayRouteTableRequest` | `src/AmazonEc2/Models/ActionCreateLocalGatewayRouteTableRequest.cs` |

### DeleteLocalGatewayRouteTable

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLocalGatewayRouteTable(DeleteLocalGatewayRouteTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteLocalGatewayRouteTableOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayRouteTableApi/DeleteLocalGatewayRouteTableOperationRequest.cs` |
| `ActionDeleteLocalGatewayRouteTableRequest` | `src/AmazonEc2/Models/ActionDeleteLocalGatewayRouteTableRequest.cs` |

### DescribeLocalGatewayRouteTables

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocalGatewayRouteTables(DescribeLocalGatewayRouteTablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeLocalGatewayRouteTablesOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayRouteTableApi/DescribeLocalGatewayRouteTablesOperationRequest.cs` |
| `ActionDescribeLocalGatewayRouteTablesRequest` | `src/AmazonEc2/Models/ActionDescribeLocalGatewayRouteTablesRequest.cs` |

