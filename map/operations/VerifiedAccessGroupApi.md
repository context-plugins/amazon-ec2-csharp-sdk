<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifiedAccessGroupApi — operations

Accessor: `client.VerifiedAccessGroupApi` · Source: `src/AmazonEc2/Api/VerifiedAccessGroupApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVerifiedAccessGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVerifiedAccessGroup(CreateVerifiedAccessGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVerifiedAccessGroupOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessGroupApi/CreateVerifiedAccessGroupOperationRequest.cs` |
| `ActionCreateVerifiedAccessGroupRequest` | `src/AmazonEc2/Models/ActionCreateVerifiedAccessGroupRequest.cs` |

### DeleteVerifiedAccessGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVerifiedAccessGroup(DeleteVerifiedAccessGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVerifiedAccessGroupOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessGroupApi/DeleteVerifiedAccessGroupOperationRequest.cs` |
| `ActionDeleteVerifiedAccessGroupRequest` | `src/AmazonEc2/Models/ActionDeleteVerifiedAccessGroupRequest.cs` |

### DescribeVerifiedAccessGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVerifiedAccessGroups(DescribeVerifiedAccessGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVerifiedAccessGroupsOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessGroupApi/DescribeVerifiedAccessGroupsOperationRequest.cs` |
| `ActionDescribeVerifiedAccessGroupsRequest` | `src/AmazonEc2/Models/ActionDescribeVerifiedAccessGroupsRequest.cs` |

### ModifyVerifiedAccessGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyVerifiedAccessGroup(ModifyVerifiedAccessGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyVerifiedAccessGroupOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessGroupApi/ModifyVerifiedAccessGroupOperationRequest.cs` |
| `ActionModifyVerifiedAccessGroupRequest` | `src/AmazonEc2/Models/ActionModifyVerifiedAccessGroupRequest.cs` |

