# Workflows SDK チェンジログ

## SDKバージョン：0.2.0
対応 API バージョン: 1.0.1

### 重要: 互換性影響のある変更
- 次の数値型プロパティが `double?` から `int?` に変更されました。これらのプロパティに `double` / `double?` 型の値を設定しているコードは、整数型に合わせて修正してください。プロパティ値を `double?` 型の変数で受け取るだけの場合は暗黙変換されるため、受け取り側の修正は不要です。
  - `CreateSubscription.PlanId`
  - `CurrentPlan.PlanId`
  - `ListPlansResponse.TaxRate`
  - `MonthAppliedPlan.BasePrice`、`IncludedSteps`、`OveragePricePerUnit`、`OverageStepUnit`、`PlanGrade`、`PlanId`
  - `Plan.BasePrice`、`Grade`、`Id`、`IncludedSteps`、`OveragePricePerUnit`、`OverageStepUnit`
  - `Suggest.Count`
- `CreateExecution.Args` に、空文字を許可しない `MinLength(1)` バリデーションが追加されました。空文字を指定している場合は、`null` または1文字以上の値に変更してください。
- `CreateExecution.Name` と `UpdateWorkflow.Name` は、`MinLength(1)` ではなく正規表現 `^[a-zA-Z0-9_\-ーぁ-んァ-ヶ一-龠]+$` で制約されています。空文字や許可されていない文字を指定している場合は、`null` または正規表現に適合する値に変更してください。

### 追加
- `CreateWorkflow.ConcurrencyMode`、`UpdateWorkflow.ConcurrencyMode`、`Workflow.ConcurrencyMode` が追加され、ワークフローの並行実行モードを設定・取得できるようになりました。
- `Execution.StepCount` が追加され、実行情報から実行のステップ数を取得できるようになりました。
- 実行履歴の種別 `Historie_Type` に、ワークフローのキャンセル状態を示す `WorkflowDidCanceled` が追加されました。履歴の種別を分岐処理している場合は、新しい状態への対応を確認してください。

## SDKバージョン：0.1.0（新規作成）
対応 API バージョン: 1.0.0
