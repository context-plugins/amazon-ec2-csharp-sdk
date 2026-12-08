<!-- Generated file — do not edit; regenerated with the SDK. -->

# EbsEncryption — operations

Accessor: `client.EbsEncryption` · Source: `src/AmazonEc2/Api/EbsEncryption.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DisableEbsEncryptionByDefault

- **Auth**: `options.Sigv4`
- **Signature**: `DisableEbsEncryptionByDefault(DisableEbsEncryptionByDefaultOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisableEbsEncryptionByDefaultOperationRequest` | `src/AmazonEc2/Requests/EbsEncryption/DisableEbsEncryptionByDefaultOperationRequest.cs` |
| `ActionDisableEbsEncryptionByDefaultRequest` | `src/AmazonEc2/Models/ActionDisableEbsEncryptionByDefaultRequest.cs` |

### EnableEbsEncryptionByDefault

- **Auth**: `options.Sigv4`
- **Signature**: `EnableEbsEncryptionByDefault(EnableEbsEncryptionByDefaultOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EnableEbsEncryptionByDefaultOperationRequest` | `src/AmazonEc2/Requests/EbsEncryption/EnableEbsEncryptionByDefaultOperationRequest.cs` |
| `ActionEnableEbsEncryptionByDefaultRequest` | `src/AmazonEc2/Models/ActionEnableEbsEncryptionByDefaultRequest.cs` |

### GetEbsEncryptionByDefault

- **Auth**: `options.Sigv4`
- **Signature**: `GetEbsEncryptionByDefault(GetEbsEncryptionByDefaultOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetEbsEncryptionByDefaultOperationRequest` | `src/AmazonEc2/Requests/EbsEncryption/GetEbsEncryptionByDefaultOperationRequest.cs` |
| `ActionGetEbsEncryptionByDefaultRequest` | `src/AmazonEc2/Models/ActionGetEbsEncryptionByDefaultRequest.cs` |

