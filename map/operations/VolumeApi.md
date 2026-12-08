<!-- Generated file — do not edit; regenerated with the SDK. -->

# VolumeApi — operations

Accessor: `client.VolumeApi` · Source: `src/AmazonEc2/Api/VolumeApi.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AttachVolume

- **Auth**: `options.Sigv4`
- **Signature**: `AttachVolume(AttachVolumeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AttachVolumeOperationRequest` | `src/AmazonEc2/Requests/VolumeApi/AttachVolumeOperationRequest.cs` |
| `ActionAttachVolumeRequest` | `src/AmazonEc2/Models/ActionAttachVolumeRequest.cs` |

### CreateVolume

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVolume(CreateVolumeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateVolumeOperationRequest` | `src/AmazonEc2/Requests/VolumeApi/CreateVolumeOperationRequest.cs` |
| `ActionCreateVolumeRequest` | `src/AmazonEc2/Models/ActionCreateVolumeRequest.cs` |

### DeleteVolume

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVolume(DeleteVolumeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteVolumeOperationRequest` | `src/AmazonEc2/Requests/VolumeApi/DeleteVolumeOperationRequest.cs` |
| `ActionDeleteVolumeRequest` | `src/AmazonEc2/Models/ActionDeleteVolumeRequest.cs` |

### DescribeVolumes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVolumes(DescribeVolumesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeVolumesOperationRequest` | `src/AmazonEc2/Requests/VolumeApi/DescribeVolumesOperationRequest.cs` |
| `ActionDescribeVolumesRequest` | `src/AmazonEc2/Models/ActionDescribeVolumesRequest.cs` |

### DetachVolume

- **Auth**: `options.Sigv4`
- **Signature**: `DetachVolume(DetachVolumeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DetachVolumeOperationRequest` | `src/AmazonEc2/Requests/VolumeApi/DetachVolumeOperationRequest.cs` |
| `ActionDetachVolumeRequest` | `src/AmazonEc2/Models/ActionDetachVolumeRequest.cs` |

### ImportVolume

- **Auth**: `options.Sigv4`
- **Signature**: `ImportVolume(ImportVolumeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ImportVolumeOperationRequest` | `src/AmazonEc2/Requests/VolumeApi/ImportVolumeOperationRequest.cs` |
| `ActionImportVolumeRequest` | `src/AmazonEc2/Models/ActionImportVolumeRequest.cs` |

### ListVolumesInRecycleBin

- **Auth**: `options.Sigv4`
- **Signature**: `ListVolumesInRecycleBin(ListVolumesInRecycleBinOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListVolumesInRecycleBinOperationRequest` | `src/AmazonEc2/Requests/VolumeApi/ListVolumesInRecycleBinOperationRequest.cs` |
| `ActionListVolumesInRecycleBinRequest` | `src/AmazonEc2/Models/ActionListVolumesInRecycleBinRequest.cs` |

### ModifyVolume

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyVolume(ModifyVolumeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyVolumeOperationRequest` | `src/AmazonEc2/Requests/VolumeApi/ModifyVolumeOperationRequest.cs` |
| `ActionModifyVolumeRequest` | `src/AmazonEc2/Models/ActionModifyVolumeRequest.cs` |

### RestoreVolumeFromRecycleBin

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreVolumeFromRecycleBin(RestoreVolumeFromRecycleBinOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RestoreVolumeFromRecycleBinOperationRequest` | `src/AmazonEc2/Requests/VolumeApi/RestoreVolumeFromRecycleBinOperationRequest.cs` |
| `ActionRestoreVolumeFromRecycleBinRequest` | `src/AmazonEc2/Models/ActionRestoreVolumeFromRecycleBinRequest.cs` |

