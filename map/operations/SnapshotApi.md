<!-- Generated file — do not edit; regenerated with the SDK. -->

# SnapshotApi — operations

Accessor: `client.SnapshotApi` · Source: `src/AmazonEc2/Api/SnapshotApi.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSnapshot(CreateSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSnapshotOperationRequest` | `src/AmazonEc2/Requests/SnapshotApi/CreateSnapshotOperationRequest.cs` |
| `ActionCreateSnapshotRequest` | `src/AmazonEc2/Models/ActionCreateSnapshotRequest.cs` |

### CreateSnapshots

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSnapshots(CreateSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateSnapshotsOperationRequest` | `src/AmazonEc2/Requests/SnapshotApi/CreateSnapshotsOperationRequest.cs` |
| `ActionCreateSnapshotsRequest` | `src/AmazonEc2/Models/ActionCreateSnapshotsRequest.cs` |

### DeleteSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSnapshot(DeleteSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSnapshotOperationRequest` | `src/AmazonEc2/Requests/SnapshotApi/DeleteSnapshotOperationRequest.cs` |
| `ActionDeleteSnapshotRequest` | `src/AmazonEc2/Models/ActionDeleteSnapshotRequest.cs` |

### DescribeSnapshots

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSnapshots(DescribeSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeSnapshotsOperationRequest` | `src/AmazonEc2/Requests/SnapshotApi/DescribeSnapshotsOperationRequest.cs` |
| `ActionDescribeSnapshotsRequest` | `src/AmazonEc2/Models/ActionDescribeSnapshotsRequest.cs` |

### ImportSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `ImportSnapshot(ImportSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ImportSnapshotOperationRequest` | `src/AmazonEc2/Requests/SnapshotApi/ImportSnapshotOperationRequest.cs` |
| `ActionImportSnapshotRequest` | `src/AmazonEc2/Models/ActionImportSnapshotRequest.cs` |

### ListSnapshotsInRecycleBin

- **Auth**: `options.Sigv4`
- **Signature**: `ListSnapshotsInRecycleBin(ListSnapshotsInRecycleBinOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListSnapshotsInRecycleBinOperationRequest` | `src/AmazonEc2/Requests/SnapshotApi/ListSnapshotsInRecycleBinOperationRequest.cs` |
| `ActionListSnapshotsInRecycleBinRequest` | `src/AmazonEc2/Models/ActionListSnapshotsInRecycleBinRequest.cs` |

### RestoreSnapshotFromRecycleBin

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreSnapshotFromRecycleBin(RestoreSnapshotFromRecycleBinOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RestoreSnapshotFromRecycleBinOperationRequest` | `src/AmazonEc2/Requests/SnapshotApi/RestoreSnapshotFromRecycleBinOperationRequest.cs` |
| `ActionRestoreSnapshotFromRecycleBinRequest` | `src/AmazonEc2/Models/ActionRestoreSnapshotFromRecycleBinRequest.cs` |

