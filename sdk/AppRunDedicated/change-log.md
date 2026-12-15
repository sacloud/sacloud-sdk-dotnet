# AppRunDedicated SDK チェンジログ

## SDKバージョン：0.4.0
対応 API バージョン: 1.4.0

### 追加
- クラスタのロードバランサ設定を取得・部分更新する API が追加されました。`client.Clusters[clusterId].Load_balancer` の `GetAsync()` / `PatchAsync()` を使用できます。ポート番号は `1～65535`（`5950～5959` を除く）を指定してください。
  - `PatchClusterLoadBalancerRequest.LetsEncryptEmail` を設定して証明書発行を有効にする場合は、HTTP-01 チャレンジ（HTTP によるドメイン所有確認）のため、80 番ポートを HTTP プロトコルで外部公開してください。

## SDKバージョン：0.3.0
対応 API バージョン: 1.3.1

### 重要: 互換性影響のある変更
- モデルの型名が次のように変更されました。旧型を明示している変数宣言、引数、キャスト等は新しい型名に変更してください。
  - レスポンス型
    - `GetApplicationResponse` → `ReadApplicationResponse`
    - `GetApplicationVersionResponse` → `ReadApplicationVersionResponse`
    - `GetAutoScalingGroupResponse` → `ReadAutoScalingGroupResponse`
    - `GetCertificateResponse` → `ReadCertificateResponse`
    - `GetClusterResponse` → `ReadClusterResponse`
    - `GetLoadBalancerResponse` → `ReadLoadBalancerResponse`
    - `GetLoadBalancerNodeResponse` → `ReadLoadBalancerNodeResponse`
    - `GetWorkerNodeResponse` → `ReadWorkerNodeResponse`
    - `GetApplicationContainersResponse` → `ListApplicationContainersResponse`
  - 一覧取得レスポンス型
    - `ListApplicationResponse` → `ListApplicationsResponse`
    - `ListApplicationVersionResponse` → `ListApplicationVersionsResponse`
    - `ListAutoScalingGroupResponse` → `ListAutoScalingGroupsResponse`
    - `ListCertificateResponse` → `ListCertificatesResponse`
    - `ListClusterResponse` → `ListClustersResponse`
    - `ListLbServiceClassResponse` → `ListLoadBalancerServiceClassesResponse`
    - `ListWorkerServiceClassResponse` → `ListWorkerServiceClassesResponse`
  - リクエスト型
    - `CreateApplication` → `CreateApplicationRequest`
    - `CreateApplicationVersion` → `CreateApplicationVersionRequest`
    - `CreateAutoScalingGroup` → `CreateAutoScalingGroupRequest`
    - `CreateCertificate` → `CreateCertificateRequest`
    - `CreateCluster` → `CreateClusterRequest`
    - `CreateLoadBalancer` → `CreateLoadBalancerRequest`
    - `UpdateApplication` → `UpdateApplicationRequest`
    - `UpdateCertificate` → `UpdateCertificateRequest`
    - `UpdateCluster` → `UpdateClusterRequest`
  - 詳細情報型
    - `ReadApplicationDetail` → `ReadApplication`
    - `ReadApplicationVersionDetail` → `ReadApplicationVersion`
    - `ReadAutoScalingGroupDetail` → `ReadAutoScalingGroup`
    - `ReadClusterDetail` → `ReadCluster`
    - `ReadLoadBalancerDetail` → `ReadLoadBalancer`
    - `ReadWorkerNodeDetail` → `WorkerNode`
  - 作成結果識別子型
    - `CreatedApplication` → `ApplicationIdentifier`
    - `CreatedAutoScalingGroup` → `AutoScalingGroupIdentifier`
    - `CreatedCertificate` → `CertificateIdentifier`
    - `CreatedCluster` → `ClusterIdentifier`
    - `CreatedLoadBalancer` → `LoadBalancerIdentifier`
  - その他の型
    - `ReadApplicationVersionSummary` → `ApplicationVersionIdentifier`
    - `ApplicationVersionDeploymentStatus` → `ApplicationVersionSummary`
    - `ApplicationContainerSummary` → `ApplicationCurrentContainer`
    - `ApplicationContainersStats` → `ApplicationCurrentContainers`
    - `ApplicationPeekDesiredContainersResponse` → `ApplicationDesiredContainers`
    - `UpdateLoadBalancerPort` → `ClusterLoadBalancerPort`
    - `CreateLoadBalancerPort_protocol` → `ClusterLoadBalancerPort_protocol`
    - `ReadWorkerNodeSummary` → `WorkerNodeSummary`
    - `ReadWorkerNodeNetworkInterface` → `WorkerNodeNetworkInterface`
    - `ReadLoadBalancerNodeInterface` → `LoadBalancerNodeInterface`
    - `ReadLoadBalancerNodeInterfaceAddress` → `LoadBalancerNodeInterfaceAddress`
    - `ReadWorkerNodeInterfaceAddress` → `WorkerNodeInterfaceAddress`
    - `ReadLoadBalancerNode` → `LoadBalancerNode`
    - `ReadLbServiceClass` → `LoadBalancerServiceClass`
    - `ReadWorkerServiceClass` → `WorkerServiceClass`
    - `NodeContainerPlacementInfo` → `WorkerNodeContainerPlacement`
    - `NodeContainerPlacementInfo_containersStats` → `WorkerNodeContainerPlacement_containersStats`
    - `NodeContainerPlacementInfo_desired` → `WorkerNodeContainerPlacement_desired`
    - `RunningContainer` → `WorkerNodeRunningContainer`
- 次の型が削除されました。参照しているコードは用途に応じて置き換えてください。
  - `CreateLoadBalancerPort` → `ClusterLoadBalancerPort`
  - `ReadLoadBalancerPort` → `ClusterLoadBalancerPort`
  - `ReadLoadBalancerPort_protocol` → `ClusterLoadBalancerPort_protocol`
  - `UpdateLoadBalancerPort_protocol` → `ClusterLoadBalancerPort_protocol`
  - `ReadLoadBalancerNodeSummary` → `LoadBalancerNode`（詳細情報）または `ReadLoadBalancerNodeResponse`（単一取得レスポンス）

### 追加
- プロジェクトのリソース制限値を取得する API が追加されました。`client.Limits.GetAsync()` を使用してください。

## SDKバージョン：0.2.0
対応 API バージョン: 1.2.1

### 重要: 互換性影響のある変更
- クラスター一覧の `Clusters` 要素型が `ReadClusterDetail` から `ReadClusterSummary` に変わり、一覧では `ClusterID`、`Created`、`Name` のみ取得できます。詳細が必要な場合は、`ClusterID` を使って個別取得 API を呼び出してください。
- `ReadClusterDetail.AutoScalingGroups` と `ReadAutoScalingGroupSummary` が削除されました。これらを参照しているコードは削除し、必要な情報の取得方法を現行 API の仕様に合わせて見直してください。

### 追加
- アプリケーション詳細に CPU・メモリのリソース充足状態を示す `EnoughResources` が追加されました。必要に応じて `Cpu` と `Memory` を参照してください。
- クラスター更新時にロードバランサーのポートを最大 5 件設定できるようになりました。必要な場合は `UpdateCluster.Ports` を指定してください。
- 環境変数の `Value` に設定できる最大文字数が 255 文字から 4096 文字に拡張されました。既存の 255 文字以内の値に変更は不要です。

## SDKバージョン：0.1.0（新規作成）
対応 API バージョン: 1.0.0
