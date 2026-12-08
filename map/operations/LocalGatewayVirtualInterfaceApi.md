<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocalGatewayVirtualInterfaceApi — operations

Accessor: `client.LocalGatewayVirtualInterfaceApi` · Source: `src/AmazonEc2/Api/LocalGatewayVirtualInterfaceApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocalGatewayVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocalGatewayVirtualInterface(CreateLocalGatewayVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateLocalGatewayVirtualInterfaceOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayVirtualInterfaceApi/CreateLocalGatewayVirtualInterfaceOperationRequest.cs` |
| `ActionCreateLocalGatewayVirtualInterfaceRequest` | `src/AmazonEc2/Models/ActionCreateLocalGatewayVirtualInterfaceRequest.cs` |

### DeleteLocalGatewayVirtualInterface

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLocalGatewayVirtualInterface(DeleteLocalGatewayVirtualInterfaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteLocalGatewayVirtualInterfaceOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayVirtualInterfaceApi/DeleteLocalGatewayVirtualInterfaceOperationRequest.cs` |
| `ActionDeleteLocalGatewayVirtualInterfaceRequest` | `src/AmazonEc2/Models/ActionDeleteLocalGatewayVirtualInterfaceRequest.cs` |

### DescribeLocalGatewayVirtualInterfaces

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocalGatewayVirtualInterfaces(DescribeLocalGatewayVirtualInterfacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeLocalGatewayVirtualInterfacesOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayVirtualInterfaceApi/DescribeLocalGatewayVirtualInterfacesOperationRequest.cs` |
| `ActionDescribeLocalGatewayVirtualInterfacesRequest` | `src/AmazonEc2/Models/ActionDescribeLocalGatewayVirtualInterfacesRequest.cs` |

