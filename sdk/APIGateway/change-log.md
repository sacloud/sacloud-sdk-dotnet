# APIGateway SDK チェンジログ

## SDKバージョン：0.2.0
対応 API バージョン: 2.1.0

### 重要: 互換性影響のある変更
- ルートおよび IP 制限で指定できるプロトコルが `https` のみに変わりました。`Http` または `HttpHttps` を参照しているコードは `Https` に変更し、HTTP 前提の構成も見直してください。
- 証明書一覧レスポンスの `Apigw` プロパティが `CertificateDTO` 型から `GetCertificates` 型に変わりました。旧型を明示しているコードは `GetCertificates` に変更してください。

### 追加
- ACME 証明書の新規発行、再発行、更新に対応しました。新規発行には `client.Certificates.Acme`、再発行には `client.Certificates[certificateId].Acme.Reissue`、更新には `client.Certificates[certificateId].Acme.Renew` を使用してください。
- 証明書一覧から SAN（`Sans`）、状態（`Status`）、状態メッセージ（`StatusMessage`）、タイプ（`Type`）、自動発行上限（`AutoIssueLimit`）を取得できるようになりました。これらの情報を利用する場合は、一覧レスポンスの各プロパティを参照してください。

## SDKバージョン：0.1.0（新規作成）
対応 API バージョン: 2.0.1
