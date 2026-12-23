# bdd-expense-approval

経費精算の承認業務を題材に、Gherkin で記述した仕様（`.feature`）を実行するサンプルの C# 版です。Java 版と同じ `.feature` を、1行も変更せずに使用します。

Java 版のリポジトリ：https://github.com/fullness-MFurukawa/bdd-expense-approval-java

段階1（リポジトリの土台）から段階6（GitHub Actions のワークフロー）までを実装しています。段階の一覧は、`docs/work/tasks.md` に示します。

## 構成

| ディレクトリ・ファイル | 内容 |
|---|---|
| `docs/requirements/regulation.md` | 経費精算規程（業務担当者が作成した原文） |
| `docs/requirements/requirements.md` | 要件定義（ユースケース記述と受け入れ基準） |
| `docs/requirements/images/` | ユースケース図の画像 |
| `docs/design/architecture.md` | アーキテクチャ（層構成、依存の向き、プロジェクトの構成） |
| `docs/design/domain.md` | ドメイン層の設計（ドメインモデル、状態遷移、業務上の失敗の表現） |
| `docs/design/infrastructure.md` | インフラストラクチャ層の設計（永続化、データベースの構成、サンプルの社員） |
| `docs/design/application.md` | アプリケーション層の設計（ユースケースの構成と実行の手順、トランザクション） |
| `docs/design/presentation.md` | プレゼンテーション層の設計（申請 API の入出力、失敗の応答、OpenAPI、Java 版との差） |
| `docs/design/testing.md` | テストの設計（テストの構成、層ごとのテストの水準、ステップ定義の構成） |
| `docs/design/decisions.md` | 設計判断の記録 |
| `docs/design/images/` | アーキテクチャ図、クラス図などの画像 |
| `docs/shared/ubiquitous-language.md` | ユビキタス言語（業務担当者と開発者が共有する用語と、その意味） |
| `docs/shared/glossary.md` | 対訳表（ユビキタス言語の用語と、クラス名、メソッド名などの対応） |
| `docs/work/tasks.md` | 実装タスク |
| `features/` | .feature（層ごとのフォルダに配置する） |
| `src/` | 実装のプロジェクト（層ごとのプロジェクト、`Shared`、`Host`） |
| `tests/` | テストのプロジェクト（C# + Reqnroll + MSTest） |
| `.github/workflows/` | GitHub Actions のワークフロー |
| `CLAUDE.md` | 規約ファイル |
| `bdd-expense-approval.slnx` | ソリューション |
| `Directory.Build.props` | すべてのプロジェクトに共通の設定 |
| `Directory.Packages.props` | 使用するライブラリの版 |

## .feature の用語の読み替え

`features/` は Java 版と同じ内容であるため、コメントと名前に Java 版の用語が含まれます。C# 版では、次のように読み替えてください。

| .feature の記述 | C# 版 |
|---|---|
| H2 | SQLite（メモリ上） |
| JPA 用のクラス | Entity Framework Core 用のクラス |
| JUnit のテスト | MSTest のテスト |
| MockMvc | `Microsoft.AspNetCore.Mvc.Testing` |
| `JpaExpenseClaimRepository`、`JpaEmployeeRepository` | `EfExpenseClaimRepository`、`EfEmployeeRepository`（CS-012） |
| `domain.model.ExpenseClaim` などのクラスの位置 | `Fullness.Expense` からの名前空間（`Domain.Model.ExpenseClaim` など） |
| 「D-」で始まる番号 | Java 版の設計判断の番号（CS-016） |

## 設計原則とデザインパターン

このプロジェクトで使用している設計原則、アーキテクチャ、ドメイン駆動設計の構成要素と、適用している箇所を示します。名前空間は、`Fullness.Expense` からの相対で示します。設計判断の内容と理由は、`CS-` で始まる番号は `docs/design/decisions.md` を、「Java 版 D-」で始まる番号は Java 版のリポジトリの `docs/design/decisions.md` を参照してください。

![アーキテクチャ図](docs/design/images/architecture.png)

### 設計原則

| 設計原則 | 適用している箇所 | 内容 | 設計判断 |
|---|---|---|---|
| 単一責任の原則 | `Domain.Service` の `ApprovalRoutePolicy`、`SubmissionPolicy` | 承認ルートの決定と申請の検証を、経費申請から分離する。 | Java 版 D-004 |
| | `Infrastructure.Adapter` の `ExpenseClaimEntityAdapter`、`EmployeeEntityAdapter` | モデルの変換を、Entity Framework Core 用のクラスから分離する。Entity Framework Core 用のクラス（`Infrastructure.Entity`）は、値の保持だけを担当する。 | CS-005、Java 版 D-093 |
| | `Application.Adapter` の `ClaimContentAdapter`、`ExpenseClaimResultAdapter` | モデルの変換を、インタラクターから分離する。インタラクターは、ユースケースの実行の手順だけを担当する。 | Java 版 D-095 |
| | `Presentation.Adapter` の `ClaimContentRequestAdapter`、`ExpenseClaimResponseAdapter` | モデルの変換を、要求と応答のクラスから分離する。要求と応答のクラス（`Presentation.Request`、`Presentation.Response`）は、値の保持だけを担当する。 | Java 版 D-096 |
| | `Presentation.Value` の `UpperSnakeCaseEnumConverter<T>` | 列挙の値（`PendingApproval`）と申請 API の表記（`PENDING_APPROVAL`）の変換を、列挙と Adapter から分離する。変換は、JSON の読み書きの際に行う。列挙は値の定義だけを、Adapter はモデルの変換だけを担当する。 | CS-013、CS-057 |
| | `Domain.Factory` の `IFactory<S, T>`、`Domain.Model` の `ExpenseClaimFactory` | 値からの集約の組み立て（復元）を、`ExpenseClaim` から分離する。新しい経費申請の作成は、`ExpenseClaim` の申請する処理が担当する。`ExpenseClaim` が公開する処理は、業務処理だけとする。 | CS-006、CS-025、Java 版 D-094 |
| 依存関係逆転の原則 | `Domain.Repository` の `IExpenseClaimRepository`、`IEmployeeRepository` と、`Infrastructure.Repository` の `EfExpenseClaimRepository`、`EfEmployeeRepository` | リポジトリのインターフェイスをドメイン層に置き、インフラストラクチャ層が実装する。ドメイン層は、永続化の方法に依存しない。 | CS-012、Java 版 D-046 |
| | `Application.Transaction` の `ITransactionManager` と、`Infrastructure.Transaction` の `EfTransactionManager` | トランザクションの管理のインターフェイスをアプリケーション層に置き、インフラストラクチャ層が実装する。インタラクターは、Entity Framework Core に依存せずに、トランザクションの範囲を定める。 | CS-043 |
| | `Application.UseCase` のユースケースのインターフェイスと、`Application.Interactor` のインタラクター | プレゼンテーション層は、インタラクターではなく、ユースケースのインターフェイスに依存する。 | CS-063、Java 版 D-069、D-071 |
| インターフェイス分離の原則 | `Application.UseCase` の `ISubmitExpenseClaimUseCase` など7つのインターフェイス | 1つのユースケースに1つのインターフェイスを対応させ、処理は `Execute` の1つだけとする。利用する側は、必要なユースケースのインターフェイスだけに依存できる。 | Java 版 D-070 |
| | `Shared.Adapter` の `IAdapter<S, T>`、`IBidirectionalAdapter<S, T>` | 変換だけのインターフェイス（`IAdapter<S, T>`）と、復元を加えたインターフェイス（`IBidirectionalAdapter<S, T>`）を分ける。 | CS-005、CS-011、Java 版 D-093 |

### アーキテクチャ

| 項目 | 適用している箇所 | 内容 | 設計判断 |
|---|---|---|---|
| クリーンアーキテクチャの層構成 | `Domain`、`Application`、`Infrastructure`、`Presentation` | 依存の向きを内側（ドメイン層）に向ける。ドメイン層は、.NET の標準ライブラリとドメイン層自身だけに依存し、ASP.NET Core と Entity Framework Core に依存しない。プレゼンテーション層は、ドメイン層のうち例外だけを参照し、要求と応答の本文にはプレゼンテーション層の列挙を使用する。 | CS-008、Java 版 D-055、D-068、D-096 |
| プロジェクトの参照による、層の依存の制限 | `src/` の層ごとのプロジェクト（`Fullness.Expense.Domain` など） | 層ごとにプロジェクトを分け、依存してよい層だけを参照する。参照に含まれない層を使用すると、ビルドが失敗する。`src/` の中ですべての層を参照するのは、起動と設定を担当する `Fullness.Expense.Host` だけとする。 | CS-004、CS-009、CS-063 |
| ユースケースとインタラクター | `Application.UseCase`、`Application.Interactor` | 『Clean Architecture』の用語に揃え、ユースケースのインターフェイスと、その実装であるインタラクターに分ける。 | Java 版 D-069、D-070 |
| Command と Result | `Application.Command`、`Application.Result` | ユースケースは、入力（Command）を受け取り、出力（Result）を返す。項目は標準の型とし、ドメイン層の型を使用しない。 | Java 版 D-095 |
| フレームワークからの独立 | `Domain.Service` の `[DomainService]`、`Domain.Factory` の `[DomainFactory]`、`Host.Config` の `DomainServiceConfiguration`、`DomainFactoryConfiguration` | ドメイン層で定義した、ASP.NET Core に依存しない属性を付け、依存性の注入への登録はドメイン層の外の設定で行う。 | CS-023、Java 版 D-045、D-094 |
| | `Shared.Exceptions` の `InternalException` | データベースへのアクセスの例外を、フレームワークに依存しない例外に変換する。アプリケーション層とプレゼンテーション層は、Entity Framework Core の例外の型に依存しない。 | CS-038、Java 版 D-072、D-075 |
| 層に属さない共通のプロジェクト | `Shared` | 複数の層で使用するクラスを置く。.NET の標準ライブラリと `Shared` 自身だけに依存する。ドメイン層は `Shared` を参照しない。 | CS-004、Java 版 D-075、D-093 |
| Adapter | `Shared.Adapter`（インターフェイス）、`Presentation.Adapter`、`Application.Adapter`、`Infrastructure.Adapter`（実装） | 層をまたぐモデルの変換を担当する。各層の Adapter は、その層の `Adapter` の名前空間に置く。 | CS-005、Java 版 D-093、D-095、D-096 |

このプロジェクトの Adapter は、「モデルの変換を担当するクラス」を指します。インターフェイスの合わないクラスを既存のインターフェイスに合わせる、GoF の Adapter パターンとは異なります。

層の依存は、プロジェクトの参照と、ArchUnitNET を使用したテスト `LayerDependencyTest` で検証しています（CS-063）。プロジェクトの参照は、層の全体の単位で依存を制限します。`LayerDependencyTest` の規則は11個で、プロジェクトの参照だけでは防げない依存を検証します。ドメイン層が .NET の標準ライブラリとドメイン層自身だけに依存すること、プレゼンテーション層が、インタラクターとアプリケーション層の Adapter に依存しないこと、ドメイン層については例外だけを参照すること、Adapter の実装を `Adapter` の名前空間に置くこと、`ExpenseClaim` のコンストラクタを呼び出すのは `ExpenseClaim` と `ExpenseClaimFactory` だけであることなどを含みます。プレゼンテーション層がインフラストラクチャ層に依存しないことは、プロジェクトの参照を1つ加えると破ることができるため、両方で検証します。規則の一覧は、`docs/design/architecture.md`「層の依存の検証」に示します。

### ドメイン駆動設計の構成要素

| 構成要素 | 適用している箇所 | 内容 | 設計判断 |
|---|---|---|---|
| エンティティ | `Domain.Model` の `ExpenseClaim`、`Employee` | 識別子（`ExpenseClaimId`、`EmployeeId`）を持ち、識別子で特定する。 | Java 版 D-043、D-047 |
| 値オブジェクト | `Domain.Model` の `Money`、`EmployeeId`、`ExpenseClaimId`、`ApprovalRoute`、列挙（`ExpenseType`、`ClaimStatus`、`ApproverRole`）、`RejectionReason` | `record` または列挙とし、値で区別する。`ApprovalRoute` には、役割の並びを順序を含めて比較する等価性を定義する。`RejectionReason` は、名前と通知する文面を保持するクラスとし、定義した4つの値だけを使用する。 | CS-021、CS-027、Java 版 D-006、D-009、D-047 |
| 集約 | `Domain.Model` の `ExpenseClaim`（集約ルート） | 申請の内容、状態、承認ルート、承認の記録をまとめる。状態の遷移は、経費申請の処理だけが行う。経費申請の生成は、申請する処理（`Submit`）と、Factory による復元に限る。 | CS-006、Java 版 D-010、D-094 |
| ドメインサービス | `Domain.Service` の `ApprovalRoutePolicy`、`SubmissionPolicy`、`ApproverRoleResolver` | 経費申請に属さない業務の判断（承認ルートの決定、申請の検証、役割の判定）を担当する。`[DomainService]` を付ける。 | CS-023、Java 版 D-004、D-044、D-045 |
| リポジトリ | `Domain.Repository` の `IExpenseClaimRepository`、`IEmployeeRepository` | 経費申請と社員を、保存する、識別子で取得する。実装はインフラストラクチャ層に置く。 | CS-026、Java 版 D-046 |
| Factory | `Domain.Factory` の `IFactory<S, T>`、`Domain.Model` の `ExpenseClaimFactory`、`ExpenseClaimSnapshot` | 組み立ての元になる値（`ExpenseClaimSnapshot`）から、経費申請の集約を組み立てる。検証と承認ルートの決定は行わない。 | CS-006、CS-025、Java 版 D-094 |

## 範囲に含めない事項

このサンプルは、認証を範囲に含めません。申請 API では、操作する社員の識別子を要求のヘッダー `X-Employee-Id` で指定します。実際のシステムでは、認証によって操作する社員を特定する必要があります。

また、参照できる範囲を制限しません。どの社員も、すべての経費申請を参照できます。

## 実行方法

.NET 10 の SDK が必要です。コマンドは、リポジトリの直下で実行します。

### ビルドする

```bash
dotnet build
```

### テストを実行する

```bash
dotnet test
```

次の236件が成功します。

| テスト | シナリオ | MSTest のテスト | 合計 |
|---|---|---|---|
| ドメイン層 | 96件 | 5件 | 101件 |
| アプリケーション層 | 51件 | 1件 | 52件 |
| インフラストラクチャ層 | 15件 | 7件 | 22件 |
| プレゼンテーション層 | 32件 | 18件 | 50件 |
| 層の依存 | — | 11件 | 11件 |
| 合計 | 194件 | 42件 | 236件 |

シナリオの一覧は、次のコマンドで確認できます。

```bash
dotnet test --list-tests
```

1つの層だけを実行する場合は、テストのプロジェクトを指定します。

```bash
dotnet test tests/Fullness.Expense.Domain.Tests
```

### GitHub Actions でテストを実行する

`master` ブランチへのプッシュと、プルリクエストを契機に、GitHub Actions のワークフロー（`.github/workflows/test.yml`）が実行されます。ワークフローは、.NET 10 を設定し、`dotnet test --logger html` ですべてのテストを実行して、テストの報告書を保存します（CS-064）。`--logger html` は、`dotnet test` の実行に、HTML の報告書の出力を加える指定です。

結果は、GitHub のリポジトリの「Actions」タブで、ワークフロー「テスト」の実行を開いて確認できます。テストの報告書は、実行のページの「Artifacts」に `test-report` の名前で保存されます。ダウンロードして展開すると、テストのプロジェクトごとのフォルダの `TestResults` に、HTML のファイルが1つずつあります。ブラウザで開くと、シナリオとテストごとの結果を確認できます。報告書は、テストが失敗した場合も保存されます。

同じ報告書は、手元でも `dotnet test --logger html` で生成できます。

### アプリケーションを起動する

```bash
dotnet run --project src/Fullness.Expense.Host
```

`http://localhost:5000` で申請 API が起動します。データベースはメモリ上の SQLite であり、停止すると内容は消えます。停止するには、Ctrl+C を押します。

起動の際に、次のサンプルの社員が登録されます。

| 社員の識別子 | 役割 |
|---|---|
| `E001` | 申請者（上長は `E002`、部門長は `E003`） |
| `E002` | 上長 |
| `E003` | 部門長 |
| `E004` | 経理部門の担当者 |

### 申請と参照の例

社員 `E001` で、今日の日付を発生日として、10,000円の交通費を申請します。操作する社員は、ヘッダー `X-Employee-Id` で指定します。

発生日には、日本時間での今日以前の日付を指定してください。アプリケーションは日本時間で今日の日付を判定するため、`$(date +%F)` が日本時間より先の日付を返す環境では、申請を受け付けません。

```bash
curl -i -X POST http://localhost:5000/api/expense-claims \
  -H "Content-Type: application/json" \
  -H "X-Employee-Id: E001" \
  -d "{\"type\":\"TRANSPORTATION\",\"amount\":10000,\"incurredOn\":\"$(date +%F)\",\"description\":\"業務のための経費\",\"receiptAttached\":true}"
```

申請を受け付けると、`201` と、経費申請を参照する URL（`Location` ヘッダー）が返ります。

```
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: /api/expense-claims/9e49a84f-bfc2-456b-b798-ccc8b9e85e3b

{"id":"9e49a84f-bfc2-456b-b798-ccc8b9e85e3b","applicantId":"E001","type":"TRANSPORTATION","amount":10000,"incurredOn":"2026-12-23","description":"業務のための経費","receiptAttached":true,"status":"PENDING_APPROVAL","approvalRoute":["SUPERVISOR"],"nextApprover":"SUPERVISOR"}
```

返された識別子を指定して、経費申請を参照します。

```bash
curl http://localhost:5000/api/expense-claims/9e49a84f-bfc2-456b-b798-ccc8b9e85e3b
```

続けて、上長（`E002`）が承認する場合は、次のように実行します。

```bash
curl -X POST http://localhost:5000/api/expense-claims/9e49a84f-bfc2-456b-b798-ccc8b9e85e3b/approval \
  -H "X-Employee-Id: E002"
```

識別子は、申請のたびに異なります。API の一覧と、失敗の応答は、`docs/design/presentation.md` を参照してください。

### Swagger UI から操作する

アプリケーションを起動した後、ブラウザで次の URL を開きます。

- Swagger UI：`http://localhost:5000/swagger-ui.html`（`/swagger-ui/index.html` に転送されます）
- 申請 API の仕様（OpenAPI、JSON）：`http://localhost:5000/v3/api-docs`

Swagger UI には、申請 API の7つの操作（経費を申請する、経費申請を承認する、差し戻す、修正して再申請する、参照する、取り下げる、精算する）が、説明と応答とともに表示されます。操作を開いて「Try it out」を押し、値を入力して「Execute」を押すと、申請 API を呼び出せます。操作する社員の識別子は、`X-Employee-Id` の欄に入力します。

Swagger UI と仕様は、常に有効にしています。これは、このプロジェクトが学習用のサンプルであり、本番の環境を持たないためです。実際のシステムでは、仕様と Swagger UI の公開の範囲を制限する必要があります（たとえば、開発の環境だけで有効にする、利用者を認証で制限する）。

#### 手順1：上長だけが承認する経費（3,000円の交通費）

1. 「経費を申請する」で、`X-Employee-Id` に `E001` を入力し、要求の本文に次の内容を入力して実行します。`incurredOn` には、日本時間での今日の日付を入力します。

   ```json
   {"type":"TRANSPORTATION","amount":3000,"incurredOn":"<今日の日付（yyyy-MM-dd）>","description":"顧客訪問の交通費","receiptAttached":true}
   ```

   `201` が返り、`status` は `PENDING_APPROVAL`、`approvalRoute` は `["SUPERVISOR"]` です。応答の `id` を控えます。
2. 「経費申請を承認する」で、`X-Employee-Id` に `E002`（上長）、`id` に控えた識別子を入力して実行します。`status` は `APPROVED` になります。
3. 「経費申請を精算する」で、`X-Employee-Id` に `E004`（経理部門の担当者）を入力して実行します。`status` は `SETTLED` になります。
4. 「経費申請を参照する」で、`id` を入力して実行すると、経費申請の内容と状態を確認できます。

#### 手順2：部門長と経理が加わる経費（150,000円の備品）

1. 「経費を申請する」で、`X-Employee-Id` に `E001` を入力し、次の内容で申請します。`approvalRoute` は `["SUPERVISOR","DEPARTMENT_HEAD","ACCOUNTING"]` になります。

   ```json
   {"type":"EQUIPMENT","amount":150000,"incurredOn":"<今日の日付（yyyy-MM-dd）>","description":"業務用の備品","receiptAttached":true}
   ```

2. 「経費申請を承認する」を、`E002`（上長）、`E003`（部門長）、`E004`（経理部門の担当者）の順に実行します。最後の承認で、`status` は `APPROVED` になります。順序を誤ると、`409`（操作を受け付けない）が返ります。
3. 「経費申請を精算する」を `E004` で実行します。`status` は `SETTLED` になります。

差戻しと再申請を試す場合は、承認の前に「経費申請を差し戻す」を `E002` で実行し、「経費申請を修正して再申請する」を `E001` で実行します。「経費申請を取り下げる」は、承認待ちまたは差戻しの状態のときに、`E001` で実行できます。
