<!-- Generated file — do not edit; regenerated with the SDK. -->

# Amis — operations

Accessor: `client.Amis` · Source: `src/AmazonEc2/Api/Amis.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateImage

- **Auth**: `options.Sigv4`
- **Signature**: `CreateImage(CreateImageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateImageOperationRequest` | `src/AmazonEc2/Requests/Amis/CreateImageOperationRequest.cs` |
| `ActionCreateImageRequest` | `src/AmazonEc2/Models/ActionCreateImageRequest.cs` |

### DeregisterImage

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterImage(DeregisterImageOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeregisterImageOperationRequest` | `src/AmazonEc2/Requests/Amis/DeregisterImageOperationRequest.cs` |
| `ActionDeregisterImageRequest` | `src/AmazonEc2/Models/ActionDeregisterImageRequest.cs` |

### DescribeImages

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeImages(DescribeImagesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeImagesOperationRequest` | `src/AmazonEc2/Requests/Amis/DescribeImagesOperationRequest.cs` |
| `ActionDescribeImagesRequest` | `src/AmazonEc2/Models/ActionDescribeImagesRequest.cs` |

