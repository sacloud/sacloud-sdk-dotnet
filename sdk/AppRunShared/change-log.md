# AppRunShared SDK チェンジログ

## SDKバージョン：0.4.0
対応 API バージョン: 1.5.0

### 重要: 互換性影響のある変更
- API の操作名統一に伴い、次のリクエストモデルの型名が変更されました。該当する型を明示しているコードは新しい型名に変更してください。
  - アプリケーション作成
    - `PostApplicationBody` → `CreateApplicationBody`
    - `PostApplicationBody_components` → `CreateApplicationBody_components`
    - `PostApplicationBody_components_deploy_source` → `CreateApplicationBody_components_deploy_source`
    - `PostApplicationBody_components_deploy_source_container_registry` → `CreateApplicationBody_components_deploy_source_container_registry`
    - `PostApplicationBody_components_max_cpu` → `CreateApplicationBody_components_max_cpu`
    - `PostApplicationBody_components_max_memory` → `CreateApplicationBody_components_max_memory`
    - `PostApplicationBody_components_probe` → `CreateApplicationBody_components_probe`
    - `PostApplicationBody_components_probe_http_get` → `CreateApplicationBody_components_probe_http_get`
    - `PostApplicationBody_components_probe_http_get_headers` → `CreateApplicationBody_components_probe_http_get_headers`
    - `PostApplicationBody_components_secret` → `CreateApplicationBody_components_secret`
  - パケットフィルタ変更
    - `PatchPacketFilter` → `PatchPacketFilterBody`
    - `PatchPacketFilter_settings` → `PatchPacketFilterBody_settings`
  - トラフィック分散変更
    - `TrafficsRequestBuilder.PutTrafficsBody` → `TrafficsRequestBuilder.UpdateTrafficBody`（`PutAsync()` に渡すリストの要素型）
    - `PutTrafficsBodyMember1` → `UpdateTrafficBodyMember1`
    - `PutTrafficsBodyMember2` → `UpdateTrafficBodyMember2`
- 次のレスポンスモデルの型名も変更されました。型を明示しているコードは、対応する操作の新しい型名に変更してください。
  - アプリケーション作成
    - `PostApplication` → `CreateApplication`
    - `PostApplication_components` → `CreateApplication_components`
    - `PostApplication_components_deploy_source` → `CreateApplication_components_deploy_source`
    - `PostApplication_components_deploy_source_container_registry` → `CreateApplication_components_deploy_source_container_registry`
    - `PostApplication_components_probe` → `CreateApplication_components_probe`
    - `PostApplication_components_probe_http_get` → `CreateApplication_components_probe_http_get`
    - `PostApplication_components_probe_http_get_headers` → `CreateApplication_components_probe_http_get_headers`
    - `PostApplication_status` → `CreateApplication_status`
  - アプリケーション取得
    - `GetApplication` → `ReadApplication`
    - `GetApplication_components` → `ReadApplication_components`
    - `GetApplication_components_deploy_source` → `ReadApplication_components_deploy_source`
    - `GetApplication_components_deploy_source_container_registry` → `ReadApplication_components_deploy_source_container_registry`
    - `GetApplication_components_probe` → `ReadApplication_components_probe`
    - `GetApplication_components_probe_http_get` → `ReadApplication_components_probe_http_get`
    - `GetApplication_components_probe_http_get_headers` → `ReadApplication_components_probe_http_get_headers`
    - `GetApplication_status` → `ReadApplication_status`
  - ユーザー作成
    - `PostUser` → `CreateUser`
    - `PostUser_limit` → `CreateUser_limit`
  - ユーザー取得
    - `GetUser` → `ReadUser`
    - `GetUser_limit` → `ReadUser_limit`
  - アプリケーション状態取得
    - `GetApplicationStatus` → `ReadApplicationStatus`
    - `GetApplicationStatus_status` → `ReadApplicationStatus_status`
  - パケットフィルタ取得
    - `GetPacketFilter` → `ReadPacketFilter`
    - `GetPacketFilter_settings` → `ReadPacketFilter_settings`
  - バージョン取得
    - `GetVersion` → `ReadVersion`
    - `GetVersion_components` → `ReadVersion_components`
    - `GetVersion_components_deploy_source` → `ReadVersion_components_deploy_source`
    - `GetVersion_components_deploy_source_container_registry` → `ReadVersion_components_deploy_source_container_registry`
    - `GetVersion_components_probe` → `ReadVersion_components_probe`
    - `GetVersion_components_probe_http_get` → `ReadVersion_components_probe_http_get`
    - `GetVersion_components_probe_http_get_headers` → `ReadVersion_components_probe_http_get_headers`
    - `GetVersion_status` → `ReadVersion_status`
  - バージョン状態取得
    - `GetVersionStatus` → `ReadVersionStatus`
    - `GetVersionStatus_status` → `ReadVersionStatus_status`
  - トラフィック分散一覧
    - `ListTraffics` → `ListTraffic`
    - `ListTraffics_data` → `ListTraffic_data`
    - `ListTraffics_meta` → `ListTraffic_meta`
    - `ListTraffics_meta_sort_order` → `ListTraffic_meta_sort_order`
  - トラフィック分散変更
    - `PutTraffics` → `UpdateTraffic`
    - `PutTraffics_data` → `UpdateTraffic_data`
    - `PutTraffics_meta` → `UpdateTraffic_meta`
  - 上記以外の一覧レスポンス `ListApplications` / `ListVersions` と、パケットフィルタ変更レスポンス `PatchPacketFilter` の型名は変更されていません。

## SDKバージョン：0.3.0
対応 API バージョン: 1.4.0

### 重要: 互換性影響のある変更
- 環境変数モデルは、次の型から共通型へ変更されました。旧型を明示しているコードは新しい型に変更してください。
  - リクエスト
    - `PostApplicationBody_components_env` → `Request.EnvItem`
    - `PatchApplicationBody_components_env` → `Request.EnvItem`
  - レスポンス
    - `Handler.GetApplication_components_env` → `Response.EnvItem`
    - `Handler.GetVersion_components_env` → `Response.EnvItem`
    - `Handler.PatchApplication_components_env` → `Response.EnvItem`
    - `Handler.PostApplication_components_env` → `Response.EnvItem`
- 次の未使用モデルが削除されました。これらを直接参照しているコードは参照を除去してください。
  - `Model.CloudctrlError`
  - `Model.DefaultError`
  - `Model.DefaultError_error`
  - `Model.User`
  - `Model.User_location_type`
- 空文字列を指定するとバリデーションエラーになる対象は、`PostApplicationBody.Name`、`PatchApplicationBody_components.Name`、`PostApplicationBody_components.Name`、`PatchApplicationBody_components_deploy_source_container_registry.Image`、`PostApplicationBody_components_deploy_source_container_registry.Image` です。該当プロパティに空文字列を設定している場合は値を見直してください。

### 追加
- アプリケーションのコンポーネントにシークレットを設定できるようになりました。シークレットの値は API のレスポンスには含まれません。

## SDKバージョン：0.2.0
対応 API バージョン: 1.3.0

### 重要: 互換性影響のある変更
- ユーザー情報取得 API の戻り値が `Stream` から `GetUser` に変更されました。戻り値を `Stream` として扱っているコードは、新しい戻り値に合わせて修正してください。
- コンテナレジストリの認証情報に空文字を指定すると、バリデーションエラーになります。認証情報を省略する場合は、空文字ではなく未設定にしてください。

### 追加
- ユーザー作成 API から作成後のユーザー情報を取得できるようになりました。
- アプリ更新時にコンテナレジストリ認証情報の扱いを `ContainerRegistryAction` で指定できるようになりました。既定値は `New` です。既存の認証情報を引き継ぐ場合は `Keep` を指定してください。

## SDKバージョン：0.1.0（新規作成）
対応 API バージョン: 1.2.0
