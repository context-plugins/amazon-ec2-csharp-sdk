<!-- Generated file — do not edit; regenerated with the SDK. -->

# IpamScopeApi — operations

Accessor: `client.IpamScopeApi` · Source: `src/AmazonEc2/Api/IpamScopeApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIpamScope

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIpamScope(CreateIpamScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateIpamScopeOperationRequest` | `src/AmazonEc2/Requests/IpamScopeApi/CreateIpamScopeOperationRequest.cs` |
| `ActionCreateIpamScopeRequest` | `src/AmazonEc2/Models/ActionCreateIpamScopeRequest.cs` |

### DeleteIpamScope

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIpamScope(DeleteIpamScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteIpamScopeOperationRequest` | `src/AmazonEc2/Requests/IpamScopeApi/DeleteIpamScopeOperationRequest.cs` |
| `ActionDeleteIpamScopeRequest` | `src/AmazonEc2/Models/ActionDeleteIpamScopeRequest.cs` |

### DescribeIpamScopes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIpamScopes(DescribeIpamScopesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeIpamScopesOperationRequest` | `src/AmazonEc2/Requests/IpamScopeApi/DescribeIpamScopesOperationRequest.cs` |
| `ActionDescribeIpamScopesRequest` | `src/AmazonEc2/Models/ActionDescribeIpamScopesRequest.cs` |

### ModifyIpamScope

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyIpamScope(ModifyIpamScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyIpamScopeOperationRequest` | `src/AmazonEc2/Requests/IpamScopeApi/ModifyIpamScopeOperationRequest.cs` |
| `ActionModifyIpamScopeRequest` | `src/AmazonEc2/Models/ActionModifyIpamScopeRequest.cs` |

