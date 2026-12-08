<!-- Generated file — do not edit; regenerated with the SDK. -->

# VpcApi — operations

Accessor: `client.VpcApi` · Source: `src/AmazonEc2/Api/VpcApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVpc

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVpc(CreateVpcOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVpcOperationRequest` | `src/AmazonEc2/Requests/VpcApi/CreateVpcOperationRequest.cs` |
| `ActionCreateVpcRequest` | `src/AmazonEc2/Models/ActionCreateVpcRequest.cs` |

### DeleteVpc

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVpc(DeleteVpcOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVpcOperationRequest` | `src/AmazonEc2/Requests/VpcApi/DeleteVpcOperationRequest.cs` |
| `ActionDeleteVpcRequest` | `src/AmazonEc2/Models/ActionDeleteVpcRequest.cs` |

### DescribeVpcs

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVpcs(DescribeVpcsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVpcsOperationRequest` | `src/AmazonEc2/Requests/VpcApi/DescribeVpcsOperationRequest.cs` |
| `ActionDescribeVpcsRequest` | `src/AmazonEc2/Models/ActionDescribeVpcsRequest.cs` |

