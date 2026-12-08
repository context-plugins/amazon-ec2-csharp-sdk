<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransitGatewayMeteringPolicyEntryApi — operations

Accessor: `client.TransitGatewayMeteringPolicyEntryApi` · Source: `src/AmazonEc2/Api/TransitGatewayMeteringPolicyEntryApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTransitGatewayMeteringPolicyEntry

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTransitGatewayMeteringPolicyEntry(CreateTransitGatewayMeteringPolicyEntryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTransitGatewayMeteringPolicyEntryOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayMeteringPolicyEntryApi/CreateTransitGatewayMeteringPolicyEntryOperationRequest.cs` |
| `ActionCreateTransitGatewayMeteringPolicyEntryRequest` | `src/AmazonEc2/Models/ActionCreateTransitGatewayMeteringPolicyEntryRequest.cs` |

### DeleteTransitGatewayMeteringPolicyEntry

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTransitGatewayMeteringPolicyEntry(DeleteTransitGatewayMeteringPolicyEntryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTransitGatewayMeteringPolicyEntryOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayMeteringPolicyEntryApi/DeleteTransitGatewayMeteringPolicyEntryOperationRequest.cs` |
| `ActionDeleteTransitGatewayMeteringPolicyEntryRequest` | `src/AmazonEc2/Models/ActionDeleteTransitGatewayMeteringPolicyEntryRequest.cs` |

### GetTransitGatewayMeteringPolicyEntries

- **Auth**: `options.Sigv4`
- **Signature**: `GetTransitGatewayMeteringPolicyEntries(GetTransitGatewayMeteringPolicyEntriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetTransitGatewayMeteringPolicyEntriesOperationRequest` | `src/AmazonEc2/Requests/TransitGatewayMeteringPolicyEntryApi/GetTransitGatewayMeteringPolicyEntriesOperationRequest.cs` |
| `ActionGetTransitGatewayMeteringPolicyEntriesRequest` | `src/AmazonEc2/Models/ActionGetTransitGatewayMeteringPolicyEntriesRequest.cs` |

