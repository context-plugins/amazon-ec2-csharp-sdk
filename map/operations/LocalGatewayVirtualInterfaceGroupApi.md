<!-- Generated file — do not edit; regenerated with the SDK. -->

# LocalGatewayVirtualInterfaceGroupApi — operations

Accessor: `client.LocalGatewayVirtualInterfaceGroupApi` · Source: `src/AmazonEc2/Api/LocalGatewayVirtualInterfaceGroupApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLocalGatewayVirtualInterfaceGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLocalGatewayVirtualInterfaceGroup(CreateLocalGatewayVirtualInterfaceGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateLocalGatewayVirtualInterfaceGroupOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayVirtualInterfaceGroupApi/CreateLocalGatewayVirtualInterfaceGroupOperationRequest.cs` |
| `ActionCreateLocalGatewayVirtualInterfaceGroupRequest` | `src/AmazonEc2/Models/ActionCreateLocalGatewayVirtualInterfaceGroupRequest.cs` |

### DeleteLocalGatewayVirtualInterfaceGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLocalGatewayVirtualInterfaceGroup(DeleteLocalGatewayVirtualInterfaceGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteLocalGatewayVirtualInterfaceGroupOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayVirtualInterfaceGroupApi/DeleteLocalGatewayVirtualInterfaceGroupOperationRequest.cs` |
| `ActionDeleteLocalGatewayVirtualInterfaceGroupRequest` | `src/AmazonEc2/Models/ActionDeleteLocalGatewayVirtualInterfaceGroupRequest.cs` |

### DescribeLocalGatewayVirtualInterfaceGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLocalGatewayVirtualInterfaceGroups(DescribeLocalGatewayVirtualInterfaceGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeLocalGatewayVirtualInterfaceGroupsOperationRequest` | `src/AmazonEc2/Requests/LocalGatewayVirtualInterfaceGroupApi/DescribeLocalGatewayVirtualInterfaceGroupsOperationRequest.cs` |
| `ActionDescribeLocalGatewayVirtualInterfaceGroupsRequest` | `src/AmazonEc2/Models/ActionDescribeLocalGatewayVirtualInterfaceGroupsRequest.cs` |

