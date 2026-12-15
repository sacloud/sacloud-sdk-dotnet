# CloudHSM SDK チェンジログ

## SDKバージョン：0.2.1
対応 API バージョン: 1.2.0

### 追加
- CloudHSM クライアントの作成時に `SakuraCloudZone` を指定できるようになりました。石狩第1・第2・第3ゾーン（`Is1a`、`Is1b`、`Is1c`）と東京第1・第2ゾーン（`Tk1a`、`Tk1b`）を選択できます。既存のコンストラクターも引き続き利用できます。
- ゾーン指定時は、渡したリクエストアダプターの `BaseUrl` が指定ゾーンの URL に上書きされます。独自 URL を設定している場合やアダプターを共有している場合は、接続先への影響を確認してください。ゾーンを指定しない既存のコンストラクターでは、空の `BaseUrl` に対する既定接続先は石狩第1ゾーンです。

## SDKバージョン：0.2.0
対応 API バージョン: 1.2.0

### 重要: 互換性影響のある変更
- CloudHSM 本体・クライアント・ソフトウェアライセンスの作成・更新で使用するリクエスト型が専用型に変更されました。旧型を渡しているコードは、対応する型に変更してください。
  - CloudHSM 作成: `WrappedCreateCloudHSM` → `WrappedCreateCloudHSMRequest`（内側の型: `CreateCloudHSM` → `CreateCloudHSMRequest`）
  - CloudHSM 更新: `WrappedCloudHSM` → `WrappedCloudHSMRequest`（内側の型: `CloudHSM` → `CloudHSMRequest`）
  - クライアント作成: `WrappedCreateCloudHSMClient` → `WrappedCreateCloudHSMClientRequest`（内側の型: `CreateCloudHSMClient` → `CreateCloudHSMClientRequest`）
  - クライアント更新: `WrappedCloudHSMClient` → `WrappedCloudHSMClientRequest`（内側の型: `CloudHSMClient` → `CloudHSMClientRequest`）
  - ソフトウェアライセンス作成: `WrappedCreateCloudHSMSoftwareLicense` → `WrappedCreateCloudHSMSoftwareLicenseRequest`（内側の型: `CreateCloudHSMSoftwareLicense` → `CreateCloudHSMSoftwareLicenseRequest`）
  - ソフトウェアライセンス更新: `WrappedCloudHSMSoftwareLicense` → `WrappedCloudHSMSoftwareLicenseRequest`（内側の型: `CloudHSMSoftwareLicense` → `CloudHSMSoftwareLicenseRequest`）
- ピア関連 API の型が変更されました。対象 API を利用しているコードは、新しい型に変更してください。
  - ピア一覧取得の戻り値: `CloudHSMPeerList` → `WrappedPeerList`
  - ピア設定リクエストの引数型: `WrappedCreateCloudHSMPeer` → `WrappedPeerRequest`
  - ピア設定リクエストの内側の型: `CreateCloudHSMPeer` → `PeerRequest`
  - ピア設定の戻り値: `Task<WrappedCloudHSMPeer>` → `Task`（結果を返さなくなりました）。戻り値を受け取っている場合は代入を削除し、`await` で完了を待ってください。
- モデル・列挙型・ライセンス詳細のアクセス型の名称が変更されました。旧型名を直接参照しているコードは、新しい型名に変更してください。
  - CloudHSM の取得・更新: `AvailabilityEnum` → `CloudHSM_Availability`、`ServiceClassEnum` → `CloudHSM_ServiceClass`
  - CloudHSM の作成: `AvailabilityEnum` → `CreateCloudHSM_Availability`、`ServiceClassEnum` → `CreateCloudHSM_ServiceClass`
  - CloudHSM クライアントモデル: `CloudHSMClient.Availability` の `AvailabilityEnum` → `CloudHSMClient_Availability`、`CreateCloudHSMClient.Availability` の `AvailabilityEnum` → `CreateCloudHSMClient_Availability`
  - ソフトウェアライセンスの取得・更新: `CloudHSMSoftwareLicenseServiceClassEnum` → `CloudHSMSoftwareLicense_ServiceClass`
  - ソフトウェアライセンス作成レスポンス: `CreateCloudHSMSoftwareLicense.ServiceClass` の `CloudHSMSoftwareLicenseServiceClassEnum` → `CreateCloudHSMSoftwareLicense_ServiceClass`
  - ソフトウェアライセンス作成リクエスト: `CreateCloudHSMSoftwareLicense.ServiceClass` の `CloudHSMSoftwareLicenseServiceClassEnum` → `CreateCloudHSMSoftwareLicenseRequest.ServiceClass` の `CreateCloudHSMSoftwareLicenseRequest_ServiceClass`
  - `CloudHSMLocalRouter` → `LocalRouter`
  - ライセンス詳細のアクセス型: `WithResource_ItemRequestBuilder` → `License_resource_ItemRequestBuilder`
- ソフトウェアライセンス関連モデルの公開プロパティ名が変更されました。旧名を参照している場合は、新しい名前に変更してください。
  - 一覧取得: `PaginatedCloudHSMSoftwareLicenseList.CloudHSMs` → `PaginatedCloudHSMSoftwareLicenseList.Licenses`
  - 更新リクエスト: `WrappedCloudHSMSoftwareLicense.CloudHSM` → `WrappedCloudHSMSoftwareLicenseRequest.License`
  - 作成リクエスト: `WrappedCreateCloudHSMSoftwareLicense.CloudHSM` → `WrappedCreateCloudHSMSoftwareLicenseRequest.License`
  - 取得・更新レスポンス: `WrappedCloudHSMSoftwareLicense.CloudHSM` → `WrappedCloudHSMSoftwareLicense.License`
  - 作成レスポンス: `WrappedCreateCloudHSMSoftwareLicense.CloudHSM` → `WrappedCreateCloudHSMSoftwareLicense.License`
- CloudHSM 本体およびソフトウェアライセンスの作成・更新リクエストでは、`Tags` の各要素に null 不可・1文字以上の検証が追加されました。null または空文字列のタグを指定している場合は、その要素を除去するか、有効な値に変更してください。

### 追加
- CloudHSM 本体の一覧、クライアント一覧、ライセンス一覧、ライセンスドキュメント一覧で、取得件数（`Count`）と開始位置（`From`）を指定できるようになりました。ページングや取得件数の制御が必要な場合に利用してください。
- ソフトウェアライセンスに紐づくドキュメントの一覧取得・詳細取得と、ダウンロード URL の取得に対応しました。ドキュメントを参照・ダウンロードする場合は、`Licenses[licenseId].Documents` の各操作を利用してください。
- CloudHSM の詳細情報に初期データ（`InitialData`）が追加され、証明書（`Certificate`）やパーティション ID・名前（`PartitionID`、`PartitionName`）を参照できるようになりました。
- `CloudHSM`、`CloudHSMClient`、`CloudHSMSoftwareLicense`、`CreateCloudHSM`、`CreateCloudHSMClient`、`CreateCloudHSMSoftwareLicense` の各モデルで、`CreatedAt` と `ModifiedAt` の setter が公開されました。

### 仕様追随
- OpenAPI 仕様を 1.0.0 から 1.2.0 に更新し、SDK バージョンを 0.1.0 から 0.2.0 に更新しました。

## SDKバージョン：0.1.0（新規作成）
対応 API バージョン: 1.0.0
