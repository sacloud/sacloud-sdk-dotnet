# ObjectStorage SDK チェンジログ

## SDKバージョン：0.2.0
対応 API バージョン: 1.7.0

### 重要: 互換性影響のある変更
- リクエスト・レスポンスモデルの型名は次の操作で変更されました。旧型を直接参照しているコードは、対応する新しい型名に変更してください。
  - クラスター一覧・取得:
    - `Handler.ListClustersRes` → `Handler.ListClustersResponse`
    - `Handler.GetClusterRes` → `Handler.ReadClusterResponse`
  - アカウントキー取得:
    - `AccountKey` → `ReadAccountKey`
  - バケット一覧・作成:
    - `BucketList` → `Handler.ListBucketsResponse`
    - `Handler.PutBucketReqBody` → `Handler.CreateBucketRequestBody`
    - `Handler.PutBucketRes` → `Handler.CreateBucketResponse`
  - レプリケーション取得・作成:
    - `Handler.GetReplicationRes` → `Handler.ReadBucketReplicationResponse`
    - `PostBucketReplication` → `CreateBucketReplication`
    - `Handler.PostReplicationRes` → `Handler.CreateBucketReplicationResponse`
  - レプリケーション先候補一覧:
    - `Handler.GetReplicableTargetsRes` → `Handler.ListBucketReplicableTargetsResponse`
  - 暗号化設定取得・更新:
    - `GetBucketEncryptionResponse` → `ReadBucketEncryptionResponse`
    - `Handler.EncryptionConfigReqBody` → `Handler.UpdateBucketEncryptionRequestBody`
    - `PutBucketEncryptionResponse` → `UpdateBucketEncryptionResponse`
  - バケットプラン取得・更新:
    - `GetBucketPlanResponse` → `ReadBucketPlanResponse`
    - `PutBucketPlanResponse` → `UpdateBucketPlanResponse`
  - パーミッションキー取得・作成・一覧:
    - 個別取得: `PermissionKey` → `Handler.ReadPermissionKeyResponse`
    - 新規発行: `PermissionKey` → `Handler.CreatePermissionKeyResponse`
    - 一覧: `PermissionKeys` → `Handler.ListPermissionKeysResponse`
  - プラン一覧・メータリング一覧:
    - `GetPlansResponse` → `ListPlansResponse`
    - `GetBucketMeteringResponse` → `ListBucketMeteringResponse`
- モデル構造も変更されました。利用しているプロパティを次の内容に合わせて確認してください。
  - クラスター一覧・取得レスポンス:
    - `Data` 要素型: `Model.Cluster` → `ClusterResponseBody`
    - `Model.Cluster.IamEndpoint` と `Model.Cluster.IamEndpointForControlPanel` は削除されました。
  - バケット一覧:
    - `Data` 要素型: `BucketList_data` → `BucketListResponseBody`
    - 要素の `Plan` 型: `BucketList_data_plan` → `BucketListResponseBody_plan`
  - バケット作成リクエスト:
    - `Plan` 型: `Handler.PutBucketReqBody_plan` → `Handler.CreateBucketRequestBody_plan`
  - バケット作成レスポンス:
    - `Data` 型: `Model.Bucket` → `BucketResponseBody`
  - レプリケーション先候補一覧:
    - `Data` 要素型: `Model.Bucket` → `BucketListResponseBody`
  - 暗号化設定レスポンス:
    - `Data` 型は `Handler.EncryptionConfigRes` から、取得用の `Handler.ReadBucketEncryptionResponse` と更新用の `Handler.UpdateBucketEncryptionResponse` に分かれました。
  - アカウントキー一覧レスポンスの `AccountKeys.Data[].Secret` と個別取得レスポンスの `AccountKey_data.Secret` は削除されました。アクセスキーの `Secret` は新規発行時のレスポンスでのみ取得できます。
  - パーミッションキー一覧・個別取得:
    - `Data` 要素型・内部型: `PermissionKey` → `PermissionKeyReadResponseBody`
    - `Id`: `long` → `string`
    - `Secret` は削除されました。
  - パーミッションキー新規発行:
    - 戻り値型: `PermissionKey` → `Handler.CreatePermissionKeyResponse`
    - `Data` 型: `PermissionKey_data` → `PermissionKeyCreateResponseBody`
    - 新しい戻り値にも `Data` は存在するため、`Id`、`Secret`、`CreatedAt` は引き続き `response.Data` 経由で取得してください。
    - `response.Data.Id`: `long` → `string`
    - `PermissionKeyCreateResponseBody` の基底型である `PermissionKey` はこれらのプロパティを直接保持しますが、これは内部モデルの構造変更です。
  - パーミッションの `BucketControls` 要素型:
    - 取得レスポンス: `BucketControl` → `BucketControlsItem`
    - 設定リクエスト: `BucketControl` → `BucketControlsBodyItem`
- パーミッション ID の指定型が `string` から `int` に変更されました。文字列で指定しているコードは整数に変更してください。
- 上記のモデル構造変更とは別に、SDK 内で使用されていない次のモデルクラスも削除されました。これらを直接参照しているコードは参照を除去してください。
  - `Error400` / `Error400_error`、`Error401` / `Error401_error`、`Error403` / `Error403_error`
  - `Error404` / `Error404_error`、`Error409` / `Error409_error`、`ErrorDefault` / `ErrorDefault_error`
  - `WithName`、`Buckets`、`Plans`
- リクエスト値のバリデーションは次のプロパティで変更されました。`BucketControlsBodyItem.BucketName` は必須となり、`^[a-z0-9][a-z0-9-]*[a-z0-9]$`、長さ3～64文字の制約が追加されました。`UpdateBucketEncryptionRequestBody.KmsKeyId` と `PlanChangeReqBody_previous_contract.ResourceId` は必須かつ `^\d{1,12}$`、`PermissionBucketControlsBody.BucketControls` は必須、`PermissionBucketControlsBody.DisplayName` は必須かつ `^.+$`、`BucketControlsBodyItem.CanRead` と `BucketControlsBodyItem.CanWrite` は必須になりました。
- バケット名パスパラメーターの検証は、`Buckets["<BucketName>"].Penalty.GetAsync()`、`Plan.GetAsync()`、`Plan.PutAsync(...)`、`Quota.GetAsync()`、`Usage.GetAsync()`、`Metering.Buckets["<BucketName>"].GetAsync(...)` で変更されました。いずれも小文字英数字とハイフンのみ、先頭・末尾は小文字英数字、長さ3～64文字です。メータリング取得では、`requestConfiguration` の有無にかかわらずクエリ検証が実行されるため、`from` と `to` を指定してください。
## SDKバージョン：0.1.0（新規作成）
対応 API バージョン: 1.5.0
