<!-- Generated file — do not edit; regenerated with the SDK. -->

# VerifiedAccessInstanceApi — operations

Accessor: `client.VerifiedAccessInstanceApi` · Source: `src/AmazonEc2/Api/VerifiedAccessInstanceApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVerifiedAccessInstance

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVerifiedAccessInstance(CreateVerifiedAccessInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVerifiedAccessInstanceOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessInstanceApi/CreateVerifiedAccessInstanceOperationRequest.cs` |
| `ActionCreateVerifiedAccessInstanceRequest` | `src/AmazonEc2/Models/ActionCreateVerifiedAccessInstanceRequest.cs` |

### DeleteVerifiedAccessInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVerifiedAccessInstance(DeleteVerifiedAccessInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVerifiedAccessInstanceOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessInstanceApi/DeleteVerifiedAccessInstanceOperationRequest.cs` |
| `ActionDeleteVerifiedAccessInstanceRequest` | `src/AmazonEc2/Models/ActionDeleteVerifiedAccessInstanceRequest.cs` |

### DescribeVerifiedAccessInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVerifiedAccessInstances(DescribeVerifiedAccessInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVerifiedAccessInstancesOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessInstanceApi/DescribeVerifiedAccessInstancesOperationRequest.cs` |
| `ActionDescribeVerifiedAccessInstancesRequest` | `src/AmazonEc2/Models/ActionDescribeVerifiedAccessInstancesRequest.cs` |

### ModifyVerifiedAccessInstance

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyVerifiedAccessInstance(ModifyVerifiedAccessInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyVerifiedAccessInstanceOperationRequest` | `src/AmazonEc2/Requests/VerifiedAccessInstanceApi/ModifyVerifiedAccessInstanceOperationRequest.cs` |
| `ActionModifyVerifiedAccessInstanceRequest` | `src/AmazonEc2/Models/ActionModifyVerifiedAccessInstanceRequest.cs` |

