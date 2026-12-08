<!-- Generated file — do not edit; regenerated with the SDK. -->

# LaunchTemplateVersionApi — operations

Accessor: `client.LaunchTemplateVersionApi` · Source: `src/AmazonEc2/Api/LaunchTemplateVersionApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLaunchTemplateVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLaunchTemplateVersion(CreateLaunchTemplateVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateLaunchTemplateVersionOperationRequest` | `src/AmazonEc2/Requests/LaunchTemplateVersionApi/CreateLaunchTemplateVersionOperationRequest.cs` |
| `ActionCreateLaunchTemplateVersionRequest` | `src/AmazonEc2/Models/ActionCreateLaunchTemplateVersionRequest.cs` |

### DeleteLaunchTemplateVersions

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLaunchTemplateVersions(DeleteLaunchTemplateVersionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteLaunchTemplateVersionsOperationRequest` | `src/AmazonEc2/Requests/LaunchTemplateVersionApi/DeleteLaunchTemplateVersionsOperationRequest.cs` |
| `ActionDeleteLaunchTemplateVersionsRequest` | `src/AmazonEc2/Models/ActionDeleteLaunchTemplateVersionsRequest.cs` |

### DescribeLaunchTemplateVersions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLaunchTemplateVersions(DescribeLaunchTemplateVersionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeLaunchTemplateVersionsOperationRequest` | `src/AmazonEc2/Requests/LaunchTemplateVersionApi/DescribeLaunchTemplateVersionsOperationRequest.cs` |
| `ActionDescribeLaunchTemplateVersionsRequest` | `src/AmazonEc2/Models/ActionDescribeLaunchTemplateVersionsRequest.cs` |

