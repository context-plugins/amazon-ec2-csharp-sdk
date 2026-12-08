<!-- Generated file — do not edit; regenerated with the SDK. -->

# SnapshotAttribute — operations

Accessor: `client.SnapshotAttribute` · Source: `src/AmazonEc2/Api/SnapshotAttribute.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeSnapshotAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSnapshotAttribute(DescribeSnapshotAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeSnapshotAttributeOperationRequest` | `src/AmazonEc2/Requests/SnapshotAttribute/DescribeSnapshotAttributeOperationRequest.cs` |
| `ActionDescribeSnapshotAttributeRequest` | `src/AmazonEc2/Models/ActionDescribeSnapshotAttributeRequest.cs` |

### ModifySnapshotAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ModifySnapshotAttribute(ModifySnapshotAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifySnapshotAttributeOperationRequest` | `src/AmazonEc2/Requests/SnapshotAttribute/ModifySnapshotAttributeOperationRequest.cs` |
| `ActionModifySnapshotAttributeRequest` | `src/AmazonEc2/Models/ActionModifySnapshotAttributeRequest.cs` |

### ResetSnapshotAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ResetSnapshotAttribute(ResetSnapshotAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ResetSnapshotAttributeOperationRequest` | `src/AmazonEc2/Requests/SnapshotAttribute/ResetSnapshotAttributeOperationRequest.cs` |
| `ActionResetSnapshotAttributeRequest` | `src/AmazonEc2/Models/ActionResetSnapshotAttributeRequest.cs` |

