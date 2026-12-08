<!-- Generated file — do not edit; regenerated with the SDK. -->

# NetworkAclApi — operations

Accessor: `client.NetworkAclApi` · Source: `src/AmazonEc2/Api/NetworkAclApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateNetworkAcl

- **Auth**: `options.Sigv4`
- **Signature**: `CreateNetworkAcl(CreateNetworkAclOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateNetworkAclOperationRequest` | `src/AmazonEc2/Requests/NetworkAclApi/CreateNetworkAclOperationRequest.cs` |
| `ActionCreateNetworkAclRequest` | `src/AmazonEc2/Models/ActionCreateNetworkAclRequest.cs` |

### DeleteNetworkAcl

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNetworkAcl(DeleteNetworkAclOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteNetworkAclOperationRequest` | `src/AmazonEc2/Requests/NetworkAclApi/DeleteNetworkAclOperationRequest.cs` |
| `ActionDeleteNetworkAclRequest` | `src/AmazonEc2/Models/ActionDeleteNetworkAclRequest.cs` |

### DescribeNetworkAcls

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeNetworkAcls(DescribeNetworkAclsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeNetworkAclsOperationRequest` | `src/AmazonEc2/Requests/NetworkAclApi/DescribeNetworkAclsOperationRequest.cs` |
| `ActionDescribeNetworkAclsRequest` | `src/AmazonEc2/Models/ActionDescribeNetworkAclsRequest.cs` |

