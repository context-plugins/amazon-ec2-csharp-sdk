<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrafficMirrorFilterRuleApi — operations

Accessor: `client.TrafficMirrorFilterRuleApi` · Source: `src/AmazonEc2/Api/TrafficMirrorFilterRuleApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrafficMirrorFilterRule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrafficMirrorFilterRule(CreateTrafficMirrorFilterRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CreateTrafficMirrorFilterRuleOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorFilterRuleApi/CreateTrafficMirrorFilterRuleOperationRequest.cs` |
| `ActionCreateTrafficMirrorFilterRuleRequest` | `src/AmazonEc2/Models/ActionCreateTrafficMirrorFilterRuleRequest.cs` |

### DeleteTrafficMirrorFilterRule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTrafficMirrorFilterRule(DeleteTrafficMirrorFilterRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteTrafficMirrorFilterRuleOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorFilterRuleApi/DeleteTrafficMirrorFilterRuleOperationRequest.cs` |
| `ActionDeleteTrafficMirrorFilterRuleRequest` | `src/AmazonEc2/Models/ActionDeleteTrafficMirrorFilterRuleRequest.cs` |

### DescribeTrafficMirrorFilterRules

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTrafficMirrorFilterRules(DescribeTrafficMirrorFilterRulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeTrafficMirrorFilterRulesOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorFilterRuleApi/DescribeTrafficMirrorFilterRulesOperationRequest.cs` |
| `ActionDescribeTrafficMirrorFilterRulesRequest` | `src/AmazonEc2/Models/ActionDescribeTrafficMirrorFilterRulesRequest.cs` |

### ModifyTrafficMirrorFilterRule

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyTrafficMirrorFilterRule(ModifyTrafficMirrorFilterRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ModifyTrafficMirrorFilterRuleOperationRequest` | `src/AmazonEc2/Requests/TrafficMirrorFilterRuleApi/ModifyTrafficMirrorFilterRuleOperationRequest.cs` |
| `ActionModifyTrafficMirrorFilterRuleRequest` | `src/AmazonEc2/Models/ActionModifyTrafficMirrorFilterRuleRequest.cs` |

