<!-- Generated file — do not edit; regenerated with the SDK. -->

# ImageApi — operations

Accessor: `client.ImageApi` · Source: `src/AmazonEc2/Api/ImageApi.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateImage2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateImage2(CreateImage2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateImage2Request` | `src/AmazonEc2/Requests/ImageApi/CreateImage2Request.cs` |
| `ActionCreateImageRequest` | `src/AmazonEc2/Models/ActionCreateImageRequest.cs` |

### DeregisterImage2

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterImage2(DeregisterImage2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeregisterImage2Request` | `src/AmazonEc2/Requests/ImageApi/DeregisterImage2Request.cs` |
| `ActionDeregisterImageRequest` | `src/AmazonEc2/Models/ActionDeregisterImageRequest.cs` |

### DescribeImages2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeImages2(DescribeImages2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeImages2Request` | `src/AmazonEc2/Requests/ImageApi/DescribeImages2Request.cs` |
| `ActionDescribeImagesRequest` | `src/AmazonEc2/Models/ActionDescribeImagesRequest.cs` |

### DisableImage

- **Auth**: `options.Sigv4`
- **Signature**: `DisableImage(DisableImageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisableImageOperationRequest` | `src/AmazonEc2/Requests/ImageApi/DisableImageOperationRequest.cs` |
| `ActionDisableImageRequest` | `src/AmazonEc2/Models/ActionDisableImageRequest.cs` |

### EnableImage

- **Auth**: `options.Sigv4`
- **Signature**: `EnableImage(EnableImageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EnableImageOperationRequest` | `src/AmazonEc2/Requests/ImageApi/EnableImageOperationRequest.cs` |
| `ActionEnableImageRequest` | `src/AmazonEc2/Models/ActionEnableImageRequest.cs` |

### ExportImage

- **Auth**: `options.Sigv4`
- **Signature**: `ExportImage(ExportImageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ExportImageOperationRequest` | `src/AmazonEc2/Requests/ImageApi/ExportImageOperationRequest.cs` |
| `ActionExportImageRequest` | `src/AmazonEc2/Models/ActionExportImageRequest.cs` |

### ImportImage

- **Auth**: `options.Sigv4`
- **Signature**: `ImportImage(ImportImageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ImportImageOperationRequest` | `src/AmazonEc2/Requests/ImageApi/ImportImageOperationRequest.cs` |
| `ActionImportImageRequest` | `src/AmazonEc2/Models/ActionImportImageRequest.cs` |

### ListImagesInRecycleBin

- **Auth**: `options.Sigv4`
- **Signature**: `ListImagesInRecycleBin(ListImagesInRecycleBinOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListImagesInRecycleBinOperationRequest` | `src/AmazonEc2/Requests/ImageApi/ListImagesInRecycleBinOperationRequest.cs` |
| `ActionListImagesInRecycleBinRequest` | `src/AmazonEc2/Models/ActionListImagesInRecycleBinRequest.cs` |

### RegisterImage

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterImage(RegisterImageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RegisterImageOperationRequest` | `src/AmazonEc2/Requests/ImageApi/RegisterImageOperationRequest.cs` |
| `ActionRegisterImageRequest` | `src/AmazonEc2/Models/ActionRegisterImageRequest.cs` |

### RestoreImageFromRecycleBin

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreImageFromRecycleBin(RestoreImageFromRecycleBinOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RestoreImageFromRecycleBinOperationRequest` | `src/AmazonEc2/Requests/ImageApi/RestoreImageFromRecycleBinOperationRequest.cs` |
| `ActionRestoreImageFromRecycleBinRequest` | `src/AmazonEc2/Models/ActionRestoreImageFromRecycleBinRequest.cs` |

