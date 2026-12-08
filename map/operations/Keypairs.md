<!-- Generated file — do not edit; regenerated with the SDK. -->

# Keypairs — operations

Accessor: `client.Keypairs` · Source: `src/AmazonEc2/Api/Keypairs.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateKeyPair

- **Auth**: `options.Sigv4`
- **Signature**: `CreateKeyPair(CreateKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateKeyPairOperationRequest` | `src/AmazonEc2/Requests/Keypairs/CreateKeyPairOperationRequest.cs` |
| `ActionCreateKeyPairRequest` | `src/AmazonEc2/Models/ActionCreateKeyPairRequest.cs` |

### DeleteKeyPair

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteKeyPair(DeleteKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteKeyPairOperationRequest` | `src/AmazonEc2/Requests/Keypairs/DeleteKeyPairOperationRequest.cs` |
| `ActionDeleteKeyPairRequest` | `src/AmazonEc2/Models/ActionDeleteKeyPairRequest.cs` |

### DescribeKeyPairs

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeKeyPairs(DescribeKeyPairsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeKeyPairsOperationRequest` | `src/AmazonEc2/Requests/Keypairs/DescribeKeyPairsOperationRequest.cs` |
| `ActionDescribeKeyPairsRequest` | `src/AmazonEc2/Models/ActionDescribeKeyPairsRequest.cs` |

### ImportKeyPair

- **Auth**: `options.Sigv4`
- **Signature**: `ImportKeyPair(ImportKeyPairOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ImportKeyPairOperationRequest` | `src/AmazonEc2/Requests/Keypairs/ImportKeyPairOperationRequest.cs` |
| `ActionImportKeyPairRequest` | `src/AmazonEc2/Models/ActionImportKeyPairRequest.cs` |

