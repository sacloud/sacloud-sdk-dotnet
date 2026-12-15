# MonitoringSuite SDK チェンジログ

## SDKバージョン：0.2.0
対応 API バージョン: 1.3.0

### 重要: 互換性影響のある変更
- 生成された RequestBuilder 型名は次の6種類で変更されました。旧型を直接使用している場合は新しい型名に変更してください。
  - `Project_resource_ItemRequestBuilder` → `ProjectResourceItemRequestBuilder`
  - `Rule_uItemRequestBuilder` → `RuleUItemRequestBuilder`
  - `WithResource_ItemRequestBuilder` → `WithResourceItemRequestBuilder`
  - `Log_resource_ItemRequestBuilder` → `LogResourceItemRequestBuilder`
  - `Metrics_resource_ItemRequestBuilder` → `MetricsResourceItemRequestBuilder`
  - `Resource_ItemRequestBuilder` → `ResourceItemRequestBuilder`
- パスパラメーターキーは次の5種類で変更されました。RequestBuilder を直接生成している場合は、新しいキー名に変更してください。
  - `project_resource_id` → `projectResourceId`
  - `rule_uid` → `ruleUid`
  - `log_resource_id` → `logResourceId`
  - `metrics_resource_id` → `metricsResourceId`
  - `resource_id` → `resourceId`
- 一部のリソース ID に `0` 以上 `999999999999` 以下の範囲チェックが追加されました。範囲外の値を指定している場合は修正してください。

## SDKバージョン：0.1.0（新規作成）
対応 API バージョン: 1.2.0
