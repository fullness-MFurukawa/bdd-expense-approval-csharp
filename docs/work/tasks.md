# 実装タスク

実装の作業を、段階ごとのタスクとして記述します。AI への作業指示は、この文書のタスクを単位として行います。

各段階では、作業の前に計画を示し、開発者の確認を受けてから進めます。コミットは、開発者が行います。

| 段階 | 内容 | 対応する .feature |
|---|---|---|
| 1 | リポジトリの土台 | — |
| 2 | ドメイン層 | 6ファイル、96件 |
| 3 | インフラストラクチャ層 | 2ファイル、15件 |
| 4 | アプリケーション層 | 7ファイル、51件 |
| 5 | プレゼンテーション層、層の依存の検証 | 1ファイル、32件 |
| 6 | GitHub Actions のワークフロー | — |

## 段階1：リポジトリの土台

- [x] 1.1 ソリューションと、空のプロジェクトを作成する
- [x] 1.2 言語に依存しない文書と `features/` を、Java 版からコピーする
- [x] 1.3 層構成の文書（`../design/architecture.md`）と、設計判断の記録（`../design/decisions.md`）を作成する
- [x] 1.4 規約ファイル（`CLAUDE.md`）、`README.md`、実装タスク（この文書）を作成する
- [x] 1.5 ビルドが成功し、190件のシナリオが認識されることを確認する

## 段階2：ドメイン層

- [x] 2.1 ドメイン層の設計の文書（`../design/domain.md`）を作成する。概念のクラス図（`docs/design/images/domain-model.png`）は、ユビキタス言語の用語で示した図であり、言語に依存しないため、Java 版から `../design/images/` にコピーする
- [x] 2.2 対訳表（`../shared/glossary.md`）を作成する
- [x] 2.3 テストの設計の文書（`../design/testing.md`）を作成する（CS-014）
- [x] 2.4 協調するドメインサービスをテストダブルに替える方法を定める。C# のメソッドは、既定では上書きできない
- [x] 2.5 ドメイン層を実装し、`features/domain/` の94件を成功させる
- [x] 2.6 承認ルートの等価性を検証する MSTest のテスト（`ApprovalRouteEqualityTest`）を作成する（CS-031）。Java 版に対応するテストはない

## 段階3：インフラストラクチャ層

- [x] 3.1 インフラストラクチャ層の設計の文書（`../design/infrastructure.md`）を作成し、対訳表に追記する
- [x] 3.2 メモリ上の SQLite の接続を保つ方法を定める。メモリ上のデータベースは、接続を閉じると消える（CS-037）
- [x] 3.3 インフラストラクチャ層を実装し、`features/infrastructure/` の15件を成功させる
- [x] 3.4 データベースへのアクセスの例外の変換を検証する MSTest のテストを、2つのリポジトリの実装のそれぞれに作成する（Java 版の `JpaExpenseClaimRepositoryExceptionTest`、`JpaEmployeeRepositoryExceptionTest` に対応する。CS-039）
- [x] 3.5 サンプルの社員の登録（`SampleEmployeeLoader`）と、起動の際の処理を作成する（CS-041）

## 段階4：アプリケーション層

- [x] 4.1 アプリケーション層の設計の文書（`../design/application.md`）を作成し、対訳表に追記する
- [x] 4.2 トランザクションの管理の方法を定める（CS-043）
- [x] 4.3 アプリケーション層を実装し、`features/application/` の49件を成功させる
- [x] 4.4 申請者が登録されていない経費申請を、システムの内部のエラーとすることを検証する MSTest のテストを作成する（Java 版の `OperatorRoleFinderTest` に対応する。CS-051）
- [x] 4.5 保存した後に例外が発生した場合に、変更が取り消されることを検証する MSTest のテスト（`EfTransactionManagerRollbackTest`）を作成する（CS-045）。Java 版に対応するテストはない
- [x] 4.6 申請と再申請の内容を検証する4件のシナリオを、Java 版から反映する（CS-032、Java 版 D-101）。シナリオは、`features/domain/` が96件、`features/application/` が51件、全体が194件になる

## 段階5：プレゼンテーション層、層の依存の検証

- [x] 5.1 プレゼンテーション層の設計の文書（`../design/presentation.md`）を作成し、対訳表に追記する
- [x] 5.2 OpenAPI の仕様と Swagger UI に使用するライブラリを選ぶ（CS-015、CS-054）
- [x] 5.3 プレゼンテーション層を実装し、`features/presentation/` の32件を成功させる
- [x] 5.4 層の依存の検証（`LayerDependencyTest`）を追加する（CS-063）
- [x] 5.5 システムの内部のエラーと、扱っていない例外を、500 の応答に変換することを検証する MSTest のテストを作成する（`ApiExceptionHandlerInternalErrorTest`。Java 版の `ApiExceptionHandlerTest` に対応する。CS-062）
- [x] 5.6 OpenAPI の仕様と Swagger UI を検証する MSTest のテストを作成する（`ExpenseClaimControllerOpenApiTest`。Java 版の `OpenApiDocumentationTest` に対応する。CS-062）
- [x] 5.7 プレゼンテーション層とドメイン層の列挙（種別、状態、役割）の値が、名前と順序ともに一致することを検証する MSTest のテストを作成する（Java 版の `ValueEnumConsistencyTest` に対応する）
- [x] 5.8 シナリオで扱わない、要求の本文の形式を検証する MSTest のテスト（`ClaimContentRequestFormatTest`）を作成する（CS-062）。Java 版に対応するテストはない

## 段階6：GitHub Actions のワークフロー

- [x] 6.1 GitHub Actions で、すべてのテストを実行し、テストの報告書を保存するワークフロー（`.github/workflows/test.yml`）を追加する（CS-064、Java 版 D-100）
- [x] 6.2 `master` ブランチへのプッシュの後に、GitHub でワークフロー「テスト」が実行され、236件のテストが成功することを確認する
- [x] 6.3 成果物 `test-report` が保存され、展開した5つの報告書を、ブラウザで開けることを確認する
