<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubnetApi — operations

Accessor: `client.SubnetApi` · Source: `src/AmazonEc2/Api/SubnetApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSubnet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSubnet(CreateSubnetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSubnetOperationRequest` | `src/AmazonEc2/Requests/SubnetApi/CreateSubnetOperationRequest.cs` |
| `ActionCreateSubnetRequest` | `src/AmazonEc2/Models/ActionCreateSubnetRequest.cs` |

### DeleteSubnet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSubnet(DeleteSubnetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSubnetOperationRequest` | `src/AmazonEc2/Requests/SubnetApi/DeleteSubnetOperationRequest.cs` |
| `ActionDeleteSubnetRequest` | `src/AmazonEc2/Models/ActionDeleteSubnetRequest.cs` |

### DescribeSubnets

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSubnets(DescribeSubnetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeSubnetsOperationRequest` | `src/AmazonEc2/Requests/SubnetApi/DescribeSubnetsOperationRequest.cs` |
| `ActionDescribeSubnetsRequest` | `src/AmazonEc2/Models/ActionDescribeSubnetsRequest.cs` |

