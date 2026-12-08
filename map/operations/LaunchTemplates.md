<!-- Generated file — do not edit; regenerated with the SDK. -->

# LaunchTemplates — operations

Accessor: `client.LaunchTemplates` · Source: `src/AmazonEc2/Api/LaunchTemplates.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLaunchTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLaunchTemplate(CreateLaunchTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateLaunchTemplateOperationRequest` | `src/AmazonEc2/Requests/LaunchTemplates/CreateLaunchTemplateOperationRequest.cs` |
| `ActionCreateLaunchTemplateRequest` | `src/AmazonEc2/Models/ActionCreateLaunchTemplateRequest.cs` |

### DeleteLaunchTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLaunchTemplate(DeleteLaunchTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteLaunchTemplateOperationRequest` | `src/AmazonEc2/Requests/LaunchTemplates/DeleteLaunchTemplateOperationRequest.cs` |
| `ActionDeleteLaunchTemplateRequest` | `src/AmazonEc2/Models/ActionDeleteLaunchTemplateRequest.cs` |

### DescribeLaunchTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLaunchTemplates(DescribeLaunchTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeLaunchTemplatesOperationRequest` | `src/AmazonEc2/Requests/LaunchTemplates/DescribeLaunchTemplatesOperationRequest.cs` |
| `ActionDescribeLaunchTemplatesRequest` | `src/AmazonEc2/Models/ActionDescribeLaunchTemplatesRequest.cs` |

### ModifyLaunchTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyLaunchTemplate(ModifyLaunchTemplateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyLaunchTemplateOperationRequest` | `src/AmazonEc2/Requests/LaunchTemplates/ModifyLaunchTemplateOperationRequest.cs` |
| `ActionModifyLaunchTemplateRequest` | `src/AmazonEc2/Models/ActionModifyLaunchTemplateRequest.cs` |

