<!-- Generated file — do not edit; regenerated with the SDK. -->

# FpgaImageApi — operations

Accessor: `client.FpgaImageApi` · Source: `src/AmazonEc2/Api/FpgaImageApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFpgaImage

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFpgaImage(CreateFpgaImageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateFpgaImageOperationRequest` | `src/AmazonEc2/Requests/FpgaImageApi/CreateFpgaImageOperationRequest.cs` |
| `ActionCreateFpgaImageRequest` | `src/AmazonEc2/Models/ActionCreateFpgaImageRequest.cs` |

### DeleteFpgaImage

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFpgaImage(DeleteFpgaImageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteFpgaImageOperationRequest` | `src/AmazonEc2/Requests/FpgaImageApi/DeleteFpgaImageOperationRequest.cs` |
| `ActionDeleteFpgaImageRequest` | `src/AmazonEc2/Models/ActionDeleteFpgaImageRequest.cs` |

### DescribeFpgaImages

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFpgaImages(DescribeFpgaImagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeFpgaImagesOperationRequest` | `src/AmazonEc2/Requests/FpgaImageApi/DescribeFpgaImagesOperationRequest.cs` |
| `ActionDescribeFpgaImagesRequest` | `src/AmazonEc2/Models/ActionDescribeFpgaImagesRequest.cs` |

