# AddOn SDK チェンジログ

## SDKバージョン：0.2.0
対応 API バージョン: 1.2.0

### 追加
- CDN リソースのキャッシュ削除操作 `Purge.PostAsync` が追加されました。
- リソース詳細取得レスポンスの `GetResourceResponse.ResourceGroup` プロパティから、リソースグループの名前とリージョンを取得できるようになりました。

### 削除
- 次の未使用モデルが削除されました。これらを直接参照しているコードは参照を除去してください。
  - `Models.ErrorInfo`
  - `Models.ErrorResponse`

## 0.1.0（新規作成）
対応 API バージョン: 1.1.1
