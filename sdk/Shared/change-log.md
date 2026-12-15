# Shared SDK チェンジログ

## SDKバージョン：0.1.12

### 追加
- `SacloudRequestAdapterFactory.Create` が返すリクエストアダプターを `ProfileRequestAdapter` として識別できるようになりました。サービス SDK でプロファイル機能対応かどうかを型で判定できます。たとえば `adapter is ProfileRequestAdapter` で確認できます。

## SDKバージョン：0.1.11

### 追加
- `SacloudRequestAdapterFactory.Create` を使用して、プロファイルから認証情報と指定したサービスのエンドポイントを読み込んだリクエストアダプターを生成できるようになりました。既定では `~/.config/sakura/default/config.yaml` を読み込み、`current` ファイルで別のプロファイルを選択できます。設定ファイルがない、内容に不備がある、または指定サービスのエンドポイントがない場合は、生成時に例外が通知されます。

## SDKバージョン：0.1.10

### 追加
- `LocalizedArrayElementMinLengthAttribute` を追加し、配列内の各文字列要素に最小長を設定できるようになりました。最小長に満たない要素がある場合、リクエスト送信前の検証でエラーになります。

## SDKバージョン：0.1.9

### 追加
- `LocalizedNotNullArrayElementsAttribute` を追加し、配列要素の `null` を禁止できるようになりました。配列自体が `null` または空の場合は許可され、`null` 要素が含まれる場合はリクエスト送信前の検証でエラーになります。

## SDKバージョン：0.1.8

### 追加
- `LocalizedUniqueArrayAttribute` を追加し、配列の要素が重複していないことを検証できるようになりました。重複がある場合はリクエスト送信前の検証でエラーになります。

## SDKバージョン：0.1.7

### 追加
- パスパラメータの検証オプションに `MaxValue` を追加しました。リソース ID など、`int` の範囲を超える値にも `long` 型の上限を設定でき、上限を超える値はリクエスト送信前の検証でエラーになります。

## SDKバージョン：0.1.6

### 重要: 互換性影響のある変更
- 名前空間を `Sakura.Sdk.*` から `Sacloud.Sdk.*` に変更しました。旧名前空間を参照しているコードは、新しい名前空間に変更してください。

## SDKバージョン：0.1.5

### 追加
- `LocalizedAllowedValuesAttribute`、`LocalizedArrayElementEnumDataTypeAttribute`、`LocalizedArrayElementMaxLengthAttribute` を追加しました。指定値が許可リストに含まれること、配列要素が指定した列挙型であること、配列内の各文字列要素が最大長以下であることを検証できます。制約を満たさない値はリクエスト送信前の検証でエラーになります。
- `LocalizedRegularExpressionAttribute` と `LocalizedArrayElementRegularExpressionAttribute` は空文字も正規表現で検証するようになりました。空文字がパターンに一致しない場合は検証エラーになります。`null` は引き続き許可されます。

## SDKバージョン：0.1.4

### 追加
- `LocalizedLengthRangeAttribute` と `LocalizedArrayElementLengthRangeAttribute` を追加し、文字列および配列内の各文字列要素の長さを範囲指定して検証できるようになりました。
- `LocalizedArrayElementRangeAttribute` を追加し、配列内の各整数値が指定範囲内であることを検証できるようになりました。
- `LocalizedAtLeastOneAttribute` を追加し、指定した複数プロパティのうち一つ以上が `null` でないことを検証できるようになりました。

上記の各制約に違反したリクエストは送信前の検証でエラーになります。

## SDKバージョン：0.1.3

### 追加
- `long` 型の nullable 値を明示的な `null` としてシリアライズできるようになりました。PATCH などで対象の値をクリアする場合に利用できます。
- `LocalizedLongRangeAttribute` を追加し、`long` 型の値を指定範囲内に制限できるようになりました。範囲外の値はリクエスト送信前の検証でエラーになります。

## SDKバージョン：0.1.2

### 追加
- `AccessTokenHelper.GetAccessTokenAsync` を追加し、サービスプリンシパルキーで署名した JWT からアクセストークンを取得できるようになりました。このメソッドで取得したトークンはキャッシュされないため、再利用する場合は呼び出し側で保持してください。

## SDKバージョン：0.1.1

- NuGet パッケージのリポジトリ URL 設定を削除しました。

## SDKバージョン：0.1.0

- 初回納品向けに SDK のバージョンを `0.1.0` に更新しました。

## SDKバージョン：0.0.4

### 追加
- `LocalizedArrayElementRegularExpressionAttribute` を追加し、配列内の各文字列要素が指定した正規表現に一致することを検証できるようになりました。一致しない要素がある場合はリクエスト送信前の検証でエラーになります。
- `ISerializationWriterExtension` にプリミティブ値コレクション用の拡張メソッドを追加しました。値が `null` の場合もプロパティを省略せず、JSON の `null` として送信できます。PATCH などで値をクリアする場合に利用してください。

## SDKバージョン：0.0.3

### 追加
- `ISerializationWriterExtension` に nullable な `int`、`string`、`DateTimeOffset`、オブジェクト用の拡張メソッドを追加しました。値が `null` の場合もプロパティを省略せず、JSON の `null` として送信できます。PATCH などで値をクリアする場合に利用してください。

## SDKバージョン：0.0.2

### 追加
- `LocalizedExactlyOneAttribute` を追加し、指定した複数プロパティのうち、一つだけが `null` でないことを検証できるようになりました。条件を満たさないリクエストは送信前の検証でエラーになります。

## SDKバージョン：0.0.1（新規作成）
