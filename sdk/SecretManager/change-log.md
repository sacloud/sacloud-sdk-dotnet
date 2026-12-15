# SecretManager SDK チェンジログ

## SDKバージョン：0.2.0
対応 API バージョン: 1.2.0

### 重要: 互換性影響のある変更
- Vault と Secret の操作で使用するリクエスト・レスポンス型が次のように変更されました。旧型を明示しているコードは、新しい型に変更してください。
  - Vault 作成リクエスト:
    - `WrappedCreateVault` → `WrappedCreateVaultRequest`
    - 内部の `CreateVault` → `CreateVaultRequest`
    - レスポンスの `WrappedCreateVault` は変更なし
  - Vault 更新リクエスト:
    - `WrappedVault` → `WrappedVaultRequest`
    - 内部の `Vault` → `VaultRequest`
    - レスポンスの `WrappedVault` は変更なし
  - Secret 作成:
    - リクエスト: `WrappedCreateSecret` → `WrappedCreateSecretRequest`
    - リクエスト内部の `CreateSecret` → `CreateSecretRequest`
    - レスポンス: `WrappedCreateSecret` → `WrappedCreateSecretResponse`
    - レスポンス内部の `CreateSecret` → `CreateSecretResponse`
  - Secret 削除リクエスト:
    - `WrappedDeleteSecret` → `WrappedDeleteSecretRequest`
    - 内部の `DeleteSecret` → `WrappedDeleteSecretRequest_Secret`
  - Secret 一覧レスポンス:
    - 外側の型: `PaginatedSecretList` → `PaginatedSecretResponseList`
    - 要素型: `Secret` → `SecretResponse`
  - Secret アンベール:
    - リクエスト: `WrappedUnvail` → `WrappedUnveilRequest`
    - リクエスト内部の `Unvail` → `UnveilRequest`
    - レスポンス: `WrappedUnvail` → `WrappedUnveilResponse`
    - レスポンス内部の `Unvail` → `UnveilResponse`
- Vault のタグ配列に `null` または空文字列の要素を指定すると、バリデーションエラーになります。該当する要素を除去するか、有効なタグに変更してください。

### 追加
- Vault と Secret の一覧取得で、取得件数と開始位置を指定できるようになりました。
- 石狩第3ゾーン（`Is1c`）を指定できるようになりました。
- 次のレスポンスに `IsOk` が追加され、操作の成功状態を確認できるようになりました。
  - `PaginatedVaultList`（Vault 一覧取得）
  - `WrappedCreateVault`（Vault 作成）
  - `WrappedVault`（Vault 取得・更新）
  - `PaginatedSecretResponseList`（Secret 一覧取得）
  - `WrappedCreateSecretResponse`（Secret 作成）
  - `WrappedUnveilResponse`（Secret アンベール）

## SDKバージョン：0.1.0（新規作成）
対応 API バージョン: 1.0.0
