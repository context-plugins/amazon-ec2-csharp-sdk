<!-- Generated file — do not edit; regenerated with the SDK. -->

# TagApi — operations

Accessor: `client.TagApi` · Source: `src/AmazonEc2/Api/TagApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTags

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTags(CreateTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTagsOperationRequest` | `src/AmazonEc2/Requests/TagApi/CreateTagsOperationRequest.cs` |
| `ActionCreateTagsRequest` | `src/AmazonEc2/Models/ActionCreateTagsRequest.cs` |

### DeleteTags

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTags(DeleteTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTagsOperationRequest` | `src/AmazonEc2/Requests/TagApi/DeleteTagsOperationRequest.cs` |
| `ActionDeleteTagsRequest` | `src/AmazonEc2/Models/ActionDeleteTagsRequest.cs` |

### DescribeTags

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTags(DescribeTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeTagsOperationRequest` | `src/AmazonEc2/Requests/TagApi/DescribeTagsOperationRequest.cs` |
| `ActionDescribeTagsRequest` | `src/AmazonEc2/Models/ActionDescribeTagsRequest.cs` |

