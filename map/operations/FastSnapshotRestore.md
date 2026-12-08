<!-- Generated file — do not edit; regenerated with the SDK. -->

# FastSnapshotRestore — operations

Accessor: `client.FastSnapshotRestore` · Source: `src/AmazonEc2/Api/FastSnapshotRestore.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeFastSnapshotRestores

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFastSnapshotRestores(DescribeFastSnapshotRestoresOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeFastSnapshotRestoresOperationRequest` | `src/AmazonEc2/Requests/FastSnapshotRestore/DescribeFastSnapshotRestoresOperationRequest.cs` |
| `ActionDescribeFastSnapshotRestoresRequest` | `src/AmazonEc2/Models/ActionDescribeFastSnapshotRestoresRequest.cs` |

### DisableFastSnapshotRestores

- **Auth**: `options.Sigv4`
- **Signature**: `DisableFastSnapshotRestores(DisableFastSnapshotRestoresOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisableFastSnapshotRestoresOperationRequest` | `src/AmazonEc2/Requests/FastSnapshotRestore/DisableFastSnapshotRestoresOperationRequest.cs` |
| `ActionDisableFastSnapshotRestoresRequest` | `src/AmazonEc2/Models/ActionDisableFastSnapshotRestoresRequest.cs` |

### EnableFastSnapshotRestores

- **Auth**: `options.Sigv4`
- **Signature**: `EnableFastSnapshotRestores(EnableFastSnapshotRestoresOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EnableFastSnapshotRestoresOperationRequest` | `src/AmazonEc2/Requests/FastSnapshotRestore/EnableFastSnapshotRestoresOperationRequest.cs` |
| `ActionEnableFastSnapshotRestoresRequest` | `src/AmazonEc2/Models/ActionEnableFastSnapshotRestoresRequest.cs` |

