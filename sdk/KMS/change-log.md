# KMS SDK チェンジログ

## SDKバージョン：0.3.0
対応 API バージョン: 1.3.0

### 重要: 互換性影響のある変更
- キー情報の即時削除操作が廃止され、次のメソッドが削除されました。これらを呼び出すコードは削除してください。
  - `WithResource_ItemRequestBuilder.DeleteAsync`
  - `WithResource_ItemRequestBuilder.ToDeleteRequestInformation`

## SDKバージョン：0.2.0
対応 API バージョン: 1.2.0

### 重要: 互換性影響のある変更
- キー操作で使用するリクエスト・レスポンス型が次のように変更されました。旧型を明示しているコードは、新しい型に変更してください。
  - キー作成
    - リクエスト: `WrappedCreateKey` → `WrappedCreateKeyRequest`
      - `Key` の内部型: `CreateKey` → `CreateKeyRequest`
    - レスポンス: `WrappedCreateKey` → `WrappedCreateKeyResponse`
      - `Key` の内部型: `CreateKey` → `CreateKeyResponse`
  - キー更新
    - リクエスト: `WrappedKey` → `WrappedKeyRequest`
      - `Key` の内部型: `Key` → `KeyRequest`
  - 状態変更
    - リクエスト: `WrappedChangeKeyStatus` → `WrappedChangeKeyStateRequest`
      - `Key` の内部型: `ChangeKeyStatus` → `ChangeKeyStateRequest`
    - レスポンス: `Stream` → `WrappedChangeKeyState`
      - `Key` の内部型: `ChangeKeyState`（旧レスポンスは `Stream` のため内部型なし）
  - 暗号化
    - リクエスト: `WrappedKeyPlain` → `WrappedEncryptionRequest`
      - `Key` の内部型: `KeyPlain` → `EncryptionRequest`
  - 復号
    - リクエスト: `WrappedKeyCipher` → `WrappedDecryptionRequest`
      - `Key` の内部型: `KeyCipher` → `DecryptionRequest`
  - 破棄予約
    - リクエスト: `WrappedScheduleDestructionKey` → `WrappedScheduleDestructionKeyRequest`
      - `Key` の内部型: `ScheduleDestructionKey` → `ScheduleDestructionKeyRequest`
    - レスポンス: `Stream` → `WrappedKeyScheduledDestruction`
      - `Key` の内部型: `KeyScheduledDestruction`（旧レスポンスは `Stream` のため内部型なし）
- enum 型名は次のように変更されました。旧型名を参照しているコードは新しい型名に変更してください。
  - キー情報
    - `KeyStatusEnum` → `Key_Status`
    - `KeyOriginEnum` → `Key_KeyOrigin`
    - `KeyServiceClassEnum` → `Key_ServiceClass`
  - キー作成レスポンス
    - `KeyOriginEnum` → `CreateKeyResponse_KeyOrigin`
  - 状態変更リクエスト
    - `ChangeKeyStatus_Status` → `ChangeKeyStateRequest_Status`
  - 暗号化リクエスト
    - `KeyEncryptAlgoEnum` → `EncryptionRequest_Algo`

### 追加
- 次の enum 型が追加されました。
  - 状態変更レスポンス
    - `ChangeKeyState_Status`
  - キー作成レスポンス
    - `CreateKeyResponse_Status`
    - `CreateKeyResponse_ServiceClass`
- キー一覧で取得件数と開始位置を指定できるようになりました。
- キーの破棄情報をレスポンスから取得できるようになりました。
- 石狩第3ゾーン（`Is1c`）を指定できるようになりました。

## SDKバージョン：0.1.0（新規作成）
対応 API バージョン: 1.0.0
