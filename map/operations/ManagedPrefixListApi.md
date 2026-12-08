<!-- Generated file — do not edit; regenerated with the SDK. -->

# ManagedPrefixListApi — operations

Accessor: `client.ManagedPrefixListApi` · Source: `src/AmazonEc2/Api/ManagedPrefixListApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateManagedPrefixList

- **Auth**: `options.Sigv4`
- **Signature**: `CreateManagedPrefixList(CreateManagedPrefixListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateManagedPrefixListOperationRequest` | `src/AmazonEc2/Requests/ManagedPrefixListApi/CreateManagedPrefixListOperationRequest.cs` |
| `ActionCreateManagedPrefixListRequest` | `src/AmazonEc2/Models/ActionCreateManagedPrefixListRequest.cs` |

### DeleteManagedPrefixList

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteManagedPrefixList(DeleteManagedPrefixListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteManagedPrefixListOperationRequest` | `src/AmazonEc2/Requests/ManagedPrefixListApi/DeleteManagedPrefixListOperationRequest.cs` |
| `ActionDeleteManagedPrefixListRequest` | `src/AmazonEc2/Models/ActionDeleteManagedPrefixListRequest.cs` |

### DescribeManagedPrefixLists

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeManagedPrefixLists(DescribeManagedPrefixListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeManagedPrefixListsOperationRequest` | `src/AmazonEc2/Requests/ManagedPrefixListApi/DescribeManagedPrefixListsOperationRequest.cs` |
| `ActionDescribeManagedPrefixListsRequest` | `src/AmazonEc2/Models/ActionDescribeManagedPrefixListsRequest.cs` |

### ModifyManagedPrefixList

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyManagedPrefixList(ModifyManagedPrefixListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyManagedPrefixListOperationRequest` | `src/AmazonEc2/Requests/ManagedPrefixListApi/ModifyManagedPrefixListOperationRequest.cs` |
| `ActionModifyManagedPrefixListRequest` | `src/AmazonEc2/Models/ActionModifyManagedPrefixListRequest.cs` |

