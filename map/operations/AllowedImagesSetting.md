<!-- Generated file — do not edit; regenerated with the SDK. -->

# AllowedImagesSetting — operations

Accessor: `client.AllowedImagesSetting` · Source: `src/AmazonEc2/Api/AllowedImagesSetting.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableAllowedImagesSettings

- **Auth**: `options.Sigv4`
- **Signature**: `DisableAllowedImagesSettings(DisableAllowedImagesSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisableAllowedImagesSettingsOperationRequest` | `src/AmazonEc2/Requests/AllowedImagesSetting/DisableAllowedImagesSettingsOperationRequest.cs` |
| `ActionDisableAllowedImagesSettingsRequest` | `src/AmazonEc2/Models/ActionDisableAllowedImagesSettingsRequest.cs` |

### EnableAllowedImagesSettings

- **Auth**: `options.Sigv4`
- **Signature**: `EnableAllowedImagesSettings(EnableAllowedImagesSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EnableAllowedImagesSettingsOperationRequest` | `src/AmazonEc2/Requests/AllowedImagesSetting/EnableAllowedImagesSettingsOperationRequest.cs` |
| `ActionEnableAllowedImagesSettingsRequest` | `src/AmazonEc2/Models/ActionEnableAllowedImagesSettingsRequest.cs` |

### GetAllowedImagesSettings

- **Auth**: `options.Sigv4`
- **Signature**: `GetAllowedImagesSettings(GetAllowedImagesSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAllowedImagesSettingsOperationRequest` | `src/AmazonEc2/Requests/AllowedImagesSetting/GetAllowedImagesSettingsOperationRequest.cs` |
| `ActionGetAllowedImagesSettingsRequest` | `src/AmazonEc2/Models/ActionGetAllowedImagesSettingsRequest.cs` |

