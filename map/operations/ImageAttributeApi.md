<!-- Generated file — do not edit; regenerated with the SDK. -->

# ImageAttributeApi — operations

Accessor: `client.ImageAttributeApi` · Source: `src/AmazonEc2/Api/ImageAttributeApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeImageAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeImageAttribute(DescribeImageAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeImageAttributeOperationRequest` | `src/AmazonEc2/Requests/ImageAttributeApi/DescribeImageAttributeOperationRequest.cs` |
| `ActionDescribeImageAttributeRequest` | `src/AmazonEc2/Models/ActionDescribeImageAttributeRequest.cs` |

### ModifyImageAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyImageAttribute(ModifyImageAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyImageAttributeOperationRequest` | `src/AmazonEc2/Requests/ImageAttributeApi/ModifyImageAttributeOperationRequest.cs` |
| `ActionModifyImageAttributeRequest` | `src/AmazonEc2/Models/ActionModifyImageAttributeRequest.cs` |

### ResetImageAttribute

- **Auth**: `options.Sigv4`
- **Signature**: `ResetImageAttribute(ResetImageAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ResetImageAttributeOperationRequest` | `src/AmazonEc2/Requests/ImageAttributeApi/ResetImageAttributeOperationRequest.cs` |
| `ActionResetImageAttributeRequest` | `src/AmazonEc2/Models/ActionResetImageAttributeRequest.cs` |

