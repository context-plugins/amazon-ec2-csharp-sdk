<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocalGatewayRouteTableVpcAssociationApi — operations

Accessor: `client.LocalGatewayRouteTableVpcAssociationApi` · Source: `src/AmazonEc2/Api/LocalGatewayRouteTableVpcAssociationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocalGatewayRouteTableVpcAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocalGatewayRouteTableVpcAssociation(CreateLocalGatewayRouteTableVpcAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateLocalGatewayRouteTableVpcAssociationOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayRouteTableVpcAssociationApi/CreateLocalGatewayRouteTableVpcAssociationOperationRequest.cs` |
| `ActionCreateLocalGatewayRouteTableVpcAssociationRequest` | `src/AmazonEc2/Models/ActionCreateLocalGatewayRouteTableVpcAssociationRequest.cs` |

### DeleteLocalGatewayRouteTableVpcAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLocalGatewayRouteTableVpcAssociation(DeleteLocalGatewayRouteTableVpcAssociationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteLocalGatewayRouteTableVpcAssociationOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayRouteTableVpcAssociationApi/DeleteLocalGatewayRouteTableVpcAssociationOperationRequest.cs` |
| `ActionDeleteLocalGatewayRouteTableVpcAssociationRequest` | `src/AmazonEc2/Models/ActionDeleteLocalGatewayRouteTableVpcAssociationRequest.cs` |

### DescribeLocalGatewayRouteTableVpcAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocalGatewayRouteTableVpcAssociations(DescribeLocalGatewayRouteTableVpcAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeLocalGatewayRouteTableVpcAssociationsOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayRouteTableVpcAssociationApi/DescribeLocalGatewayRouteTableVpcAssociationsOperationRequest.cs` |
| `ActionDescribeLocalGatewayRouteTableVpcAssociationsRequest` | `src/AmazonEc2/Models/ActionDescribeLocalGatewayRouteTableVpcAssociationsRequest.cs` |

