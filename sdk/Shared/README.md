# 共通ライブラリプロジェクト

## 基本情報

さくらのクラウドの各サービス向け C# SDK で共通して利用される処理をまとめた C# ライブラリです。

> [!IMPORTANT]
> `Sacloud.Sdk.Shared` は各 SDK の内部実装から参照されることを目的としたライブラリです。  
> アプリケーション開発者が本パッケージを単体で直接インストールして利用することは想定していません。  
> さくらのクラウドの各サービスを利用する場合は、対応するサービス別 SDK（例: `Sacloud.Sdk.AppRunDedicated`）をご利用ください。

:warning:  v1.0に達するまでは互換性のない形で変更される可能性がありますのでご注意ください。

### パッケージ仕様

- パッケージ名: `Sacloud.Sdk.Shared`
- 目的:
    - 各サービス SDK に共通する処理を一元管理します。
    - 個々のサービス SDK はこのライブラリを内部依存として利用します。
- 対応言語 / ランタイム:
    - C# 7.3 以降
    - .NET Standard 2.0 対応

## 提供機能

本ライブラリが提供する主な機能は以下のとおりです。

### SDK設定とプロファイル (`sdk/Shared/src/Configuration/`, `sdk/Shared/src/Profiles/`)

SDKの接続先や認証情報をプロファイルから解決し、解決結果を検証する機能を提供します。
プロファイルは読み込み専用で、各プロファイルの設定ファイルには`config.yaml`を使用します。

以下の設定・プロファイル関連クラスはすべて`internal`の内部実装です。アプリケーションからは`SacloudRequestAdapterFactory.Create`を使用してください。

| クラス名 | 説明 |
|---|---|
| `SdkConfigurationResolver` | プロファイルから解決済み設定を作成 |
| `SdkConfiguration` | 認証情報、エンドポイント、プロファイル情報を保持する解決済み設定 |
| `SdkConfigurationValidator` | APIキーの組み合わせ、サービスプリンシパル情報、秘密鍵パス、エンドポイントを検証 |
| `ProfileDirectoryResolver` | 環境変数またはホームディレクトリからプロファイル保存先を解決 |
| `ProfileStore` | `config.yaml`の一覧・読み込みと、現在のプロファイル名の取得 |
| `Profile` | 読み込んだプロファイル名、設定値、ファイルパスを保持 |

`current`ファイルで指定したプロファイルを読み込みます。`current`ファイルがない、または空の場合は`default`プロファイルを読み込みます。読み込むプロファイルの`config.yaml`が存在しない場合は`FileNotFoundException`をスローします。エンドポイント名は小文字に正規化され、URL末尾の`/`は除去されます。

プロファイル保存先の基準ディレクトリは、`SAKURA_PROFILE_DIR`、`XDG_CONFIG_HOME/sakura`、ホームディレクトリ配下の`.config/sakura`の順で決まります。  
`SAKURA_PROFILE_DIR`と`XDG_CONFIG_HOME`には絶対パスを指定してください。

| 設定 | `config.yaml`の保存先 |
|---|---|
| `SAKURA_PROFILE_DIR=/path/to/SAKURA` | `/path/to/SAKURA/default/config.yaml` |
| `XDG_CONFIG_HOME=/path/to/config` | `/path/to/config/sakura/default/config.yaml` |
| `XDG_CONFIG_HOME=~/.config` | `~/.config/sakura/default/config.yaml`（`~`はホームディレクトリ） |
| どちらも未設定 | `~/.config/sakura/default/config.yaml` |

プロファイルファイルの例：

```yaml
version: 1
credentials:
  access_token: <access-token>
  access_token_secret: <access-token-secret>
  service_principal_id: <service-principal-id>
  service_principal_key_kid: <service-principal-key-kid>
  private_key: '-----BEGIN RSA PRIVATE KEY-----...'
  private_key_path: /path/to/private-key.pem
endpoints:
  apigw: https://api.example.com/api/cloud/1.1
```

`private_key`にはPEM本文を直接指定できます。

`private_key_path`にはPEMファイルのパスを指定します。  
パスの先頭が`~/`または`~\`の場合はユーザーホームディレクトリへ展開されます。

`endpoints`の値にはHTTPまたはHTTPSの絶対URLを指定してください。

#### 設定解決とAdapter生成の例

`Create`を使用すると、設定解決とRequestAdapter生成をまとめて実行できます。`current`ファイルで指定されたプロファイル（未指定の場合は`default`）の`config.yaml`を読み込み、引数で指定したサービスのエンドポイントを設定します。

```csharp
using Sacloud.Sdk.APIGateway;
using Sacloud.Sdk.Shared.Authentication;

using (ProfileRequestAdapter adapter = SacloudRequestAdapterFactory.Create("apigw"))
{
  APIGatewayClient client = new APIGatewayClient(adapter);
  // clientを使ってAPIを呼び出します。
}
```

`Create`の第2引数には任意で`ILoggerFactory`を、第3引数には独自の`HttpClient`を渡せます。`HttpClient`を省略するとKiotaの既定HTTPクライアントを使用します。指定した`HttpClient`はAPI通信とサービスプリンシパル認証のトークン取得に使用します。

呼び出しごとに設定を読み込み、キャッシュしません。ファイル未検出、設定不備、サービスのエンドポイント未設定などの例外は呼び出し元に通知します。解決済み設定を直接受け取る生成メソッドは提供しません。

### 認証とリクエストアダプター (`sdk/Shared/src/Authentication/`)

各サービス SDK が解決済み設定を使用してKiotaの認証プロバイダーとリクエストアダプターを生成する機能を提供します。APIキー認証、サービスプリンシパル認証、匿名認証に対応します。

| クラス名 | 説明 |
|---|---|
| `AuthenticationProviderFactory` | 設定された認証情報に対応するKiota認証プロバイダーを生成 |
| `SacloudRequestAdapterFactory` | `Create`でプロファイルを読み込み、サービスのエンドポイントと認証プロバイダーを設定した`ProfileRequestAdapter`を生成。独自の`HttpClient`も指定可能 |
| `ProfileRequestAdapter` | プロファイルを読み込んだリクエストアダプター。`HttpClientRequestAdapter`の派生型で、`SacloudRequestAdapterFactory.Create`の戻り値型 |
| `ServicePrincipalJwtGenerator` | サービスプリンシパルID・キーID・RSA秘密鍵からRS256署名JWTを生成 |
| `RsaPemKeyReader` | PEM形式のRSA秘密鍵を読み込む内部クラス |
| `ServicePrincipalAccessTokenProvider` | JWT bearer grantで取得したアクセストークンをKiotaのBearer認証へ提供 |
| `ServicePrincipalAccessTokenCache` | アクセストークンをプロバイダー内のメモリに有効期限付きで保持 |

この表のうち、公開 API は`SacloudRequestAdapterFactory.Create`と`ProfileRequestAdapter`型です。それ以外のクラスは`internal`の内部実装です。

`AuthenticationProviderFactory`はサービスプリンシパル情報がある場合にBearer認証を、APIキー情報がある場合にBasic認証を生成します。認証情報がない場合は匿名認証プロバイダーを生成します。`SacloudRequestAdapterFactory`は指定したサービス名のエンドポイントを`BaseUrl`に設定します。

サービスプリンシパル用JWTは、IDを`iss`と`sub`に、トークンエンドポイントを`aud`に設定し、キーIDを`kid`に含めます。有効期間は5分で、`nbf`には60秒の猶予を設けます。アクセストークンはプロバイダーのメモリに保持し、有効期限の30秒前から再取得します。ファイルには保存しません。

#### アクセストークン取得 (`sdk/Shared/src/Helpers/`, `sdk/Shared/src/Models/`)

IAM SDKへの依存を持たず、IAMのトークンエンドポイントを`HttpClient`で直接呼び出します。

| クラス名 | 説明 |
|---|---|
| `AccessTokenHelper` | JWT bearer grantリクエストを送信し、アクセストークンレスポンスを取得 |
| `ServicePrincipalOAuth2AccessToken` | アクセストークン、期限、種類、スコープを保持するレスポンスモデル |

`token_expired_at` がない場合は、トークン取得時刻と `expires_in` から有効期限を算出します。キャッシュはプロバイダーの有効期間中だけメモリに保持され、永続化されません。

##### 使用例

```csharp
using Sacloud.Sdk.Shared.Helpers;
using Sacloud.Sdk.Shared.Models;

// JWT はサービスプリンシパルキーの秘密鍵で署名して事前に生成しておく
string jwt = /* 生成済み JWT */;

// アクセストークンを取得する
ServicePrincipalOAuth2AccessToken result = await AccessTokenHelper.GetAccessTokenAsync(jwt);
string accessToken = result.AccessToken;
```

引数の詳細：

| 引数 | 型 | 必須 | 説明 |
|---|---|---|---|
| `jwt` | `string` | ✓ | サービスプリンシパルキーで署名した JWT |
| `httpClient` | `HttpClient` | - | 省略時は既定の静的インスタンスを使用 |
| `loggerFactory` | `ILoggerFactory` | - | 省略時はログ出力なし |
| `cancellationToken` | `CancellationToken` | - | キャンセル用トークン |

トークン送信先は `https://secure.sakura.ad.jp/cloud/api/iam/1.0/service-principals/oauth2/token` に固定されており、引数では変更できません。

`AccessTokenHelper.GetAccessTokenAsync` を直接呼び出した場合、取得したアクセストークンはメモリへキャッシュされません。  
トークンを再利用したい場合は、呼び出し側で `AccessToken` と有効期限を保持してください。キャッシュ付きでアクセストークンを利用するには、`SacloudRequestAdapterFactory.Create` で生成したリクエストアダプターを使用します。

### リクエストバリデーション (`sdk/Shared/src/Attributes/`, `sdk/Shared/src/Validation/`)

SDK がリクエストを送信する前にパスパラメータ、クエリパラメータ、リクエストボディを検証する仕組みと、モデルに付与するカスタム属性を提供します。

| クラス名 | 説明 |
|---|---|
| `RequestParameterValidator` | リクエストパラメータの検証ロジック |
| `PathParameterValidationOptions` | パスパラメータの検証オプション |
| `LocalizedRequiredAttribute` | 必須項目のバリデーション |
| `LocalizedRangeAttribute` | `int` 整数値の範囲バリデーション |
| `LocalizedLongRangeAttribute` | `long` 整数値の範囲バリデーション |
| `LocalizedMinimumAttribute` / `LocalizedMaximumAttribute` | 数値の最小値・最大値バリデーション |
| `LocalizedLengthAttribute` | 特定の文字列長バリデーション |
| `LocalizedLengthRangeAttribute` | 文字列の最小・最大長バリデーション |
| `LocalizedMinLengthAttribute` / `LocalizedMaxLengthAttribute` | 文字列の最小・最大長バリデーション |
| `LocalizedRegularExpressionAttribute` | 正規表現バリデーション |
| `LocalizedEnumDataTypeAttribute` | 列挙型バリデーション |
| `LocalizedDeniedValuesAttribute` | 指定値の禁止バリデーション |
| `LocalizedAllowedValuesAttribute` | 指定値の許可バリデーション |
| `LocalizedIpv4AddressAttribute` | IPv4 アドレス形式バリデーション |
| `LocalizedArrayElementCountAttribute` | 配列の最大要素数バリデーション |
| `LocalizedArrayElementSpecificCountAttribute` | 配列の特定要素数バリデーション |
| `LocalizedArrayElementRangeAttribute` | 配列要素の数値範囲バリデーション |
| `LocalizedArrayElementLengthRangeAttribute` | 配列要素（文字列）の最小・最大長バリデーション |
| `LocalizedArrayElementMinLengthAttribute` | 配列要素（文字列）の最小長バリデーション |
| `LocalizedArrayElementMaxLengthAttribute` | 配列要素（文字列）の最大長バリデーション |
| `LocalizedArrayElementRegularExpressionAttribute` | 配列要素の正規表現バリデーション |
| `LocalizedArrayElementEnumDataTypeAttribute` | 配列要素の列挙型バリデーション |
| `LocalizedNotNullArrayElementsAttribute` | 配列要素の null 禁止バリデーション（配列自体の null と空配列は許可） |
| `LocalizedNotEmptyArrayAttribute` | 空配列禁止バリデーション |
| `LocalizedUniqueArrayAttribute` | 配列要素の重複禁止バリデーション |
| `LocalizedAtLeastOneAttribute` | 1 プロパティ以上指定バリデーション |
| `LocalizedExactlyOneAttribute` | 1 プロパティのみ指定バリデーション |
| `LocalizedMutualExclusivityAttribute` | プロパティ相互排他バリデーション |

### シリアライゼーション拡張 (`sdk/Shared/src/Extensions/`)

Kiota の `ISerializationWriter` に対する拡張メソッドを提供します。

| クラス名 | 説明 |
|---|---|
| `ISerializationWriterExtension` | シリアライゼーション処理の拡張メソッド群 |

### エラーハンドリング (`sdk/Shared/src/Models/`, `sdk/Shared/src/Helpers/`)

API エラーのモデルとログ出力ヘルパーを提供します。

| クラス名 | 説明 |
|---|---|
| `ApiError` | API エラー情報を保持するモデルクラス |
| `ApiErrorLogger` | API エラーをログ出力するヘルパークラス |
