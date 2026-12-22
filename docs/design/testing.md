# テストの設計

テストの構成、層ごとのテストの水準、シナリオの書式、シナリオを作成する対象、ステップ定義の構成、MSTest のテストに残すものを記述します。設計の判断は開発者が行い、AI はこの文書に従います。判断の理由は `decisions.md` に記録します。

## 1. テストの構成

テストの対象のクラス、.feature、ステップ定義を1対1に対応させます（CS-008）。

| 要素 | 配置と名前 | 例 |
|---|---|---|
| テストの対象のクラス | `src/` のプロジェクト | `Fullness.Expense.Domain.Model.ExpenseClaim` |
| .feature | `features/` の配下の、名前空間に対応するフォルダに置き、`<対象のクラス>.feature` とする | `features/domain/model/ExpenseClaim.feature` |
| ステップ定義 | 層ごとのテストのプロジェクトに、対象のクラスと同じ名前空間で置き、`<対象のクラス>TestSteps` とする | `Fullness.Expense.Domain.Model.ExpenseClaimTestSteps` |

.feature を実行するテストのクラスは、Reqnroll がビルドの際に .feature から生成します。クラスの名前は、機能の名前から作られます（`ExpenseClaimの業務処理Feature` など）。生成されたコードは `obj/` に出力されるため、リポジトリには含まれません（CS-018）。

リポジトリの実装の2つのクラスは、クラスと .feature の名前が一致しません（CS-012）。

| 層 | テストの対象のクラス | 水準 | タグ |
|---|---|---|---|
| ドメイン層（`Domain.Model`） | `ExpenseClaim`、`ApprovalRoute`、`RejectionReason` | 単体テスト | `@unit` |
| ドメイン層（`Domain.Service`） | `ApprovalRoutePolicy`、`SubmissionPolicy`、`ApproverRoleResolver` | 単体テスト | `@unit` |
| インフラストラクチャ層（`Infrastructure.Repository`） | `EfExpenseClaimRepository`、`EfEmployeeRepository` | 結合テスト | `@integration` |
| アプリケーション層（`Application.Interactor`） | 7つのインタラクター | 結合テスト | `@integration`、フローの番号 |
| プレゼンテーション層（`Presentation.Controller`） | `ExpenseClaimController` | 結合テスト | `@integration`、フローの番号 |

テストのプロジェクトの構成は、`architecture.md`「4. テストのプロジェクトの構成」に従います。テストに関わるクラスは、次のとおりです。

| プロジェクト | 名前空間 | クラス |
|---|---|---|
| `Fullness.Expense.Domain.Tests` | `Fullness.Expense.Domain.Model` | `ExpenseClaimTestSteps`、`ApprovalRouteTestSteps`、`RejectionReasonTestSteps` |
| | `Fullness.Expense.Domain.Model` | `ApprovalRouteEqualityTest`（MSTest のテスト。「6. MSTest のテスト」） |
| | `Fullness.Expense.Domain.Service` | `ApprovalRoutePolicyTestSteps`、`SubmissionPolicyTestSteps`、`ApproverRoleResolverTestSteps` |
| | `Fullness.Expense.Steps.Unit` | `CommonSteps`、`UnitScenarioContext`（単体テストだけで使用する） |
| `Fullness.Expense.Infrastructure.Tests` | `Fullness.Expense.Infrastructure.Repository` | `EfExpenseClaimRepositoryTestSteps`、`EfEmployeeRepositoryTestSteps`、`RepositoryTestConfiguration` |
| | `Fullness.Expense.Infrastructure.Repository` | `EfExpenseClaimRepositoryExceptionTest`、`EfEmployeeRepositoryExceptionTest`（MSTest のテスト。「6. MSTest のテスト」） |
| | `Fullness.Expense.Infrastructure.Transaction` | `EfTransactionManagerRollbackTest`（MSTest のテスト。「6. MSTest のテスト」） |
| `Fullness.Expense.Application.Tests` | `Fullness.Expense.Application.Interactor` | 7つのインタラクターの `TestSteps`、`InteractorCommonSteps`、`InteractorScenarioContext`、`InteractorTestConfiguration` |
| | `Fullness.Expense.Application.Interactor` | `OperatorRoleFinderExceptionTest`（MSTest のテスト。「6. MSTest のテスト」） |
| `Fullness.Expense.Presentation.Tests` | `Fullness.Expense.Presentation.Controller` | `ExpenseClaimControllerTestSteps`、`ControllerTestConfiguration` |
| | `Fullness.Expense.Presentation.Controller` | `ExpenseClaimControllerOpenApiTest`（MSTest のテスト。「6. MSTest のテスト」） |
| | `Fullness.Expense.Presentation.Handler` | `ApiExceptionHandlerInternalErrorTest`（同上） |
| | `Fullness.Expense.Presentation.Request` | `ClaimContentRequestFormatTest`（同上） |
| | `Fullness.Expense.Presentation.Value` | `ValueEnumConsistencyTest`（同上） |
| `Fullness.Expense.Architecture.Tests` | `Fullness.Expense` | `LayerDependencyTest`（同上） |
| `Fullness.Expense.Tests.Common` | `Fullness.Expense.Steps.Common` | `ParameterTypes`、`StepValueConverter`（単体テストと結合テストで共通に使用する）、`TestClock`（結合テストで使用する） |

## 2. 層ごとのテストの水準

| テストの対象 | 水準 | 協調するクラス |
|---|---|---|
| ドメイン層 | 単体テスト | テストダブルに替える |
| リポジトリの実装 | 結合テスト | Entity Framework Core と SQLite は実物 |
| インタラクター | 結合テスト | ドメイン層とリポジトリの実装は実物 |
| コントローラ | 結合テスト | すべての層は実物 |

### ドメイン層

- 業務処理のメソッドごとに、規則のすべての場合と、境界値を検証します。
- 協調するクラスは、テストダブルに替えます。`ExpenseClaim` の申請する処理と再申請する処理に渡す申請の検証（`SubmissionPolicy`）と承認ルートの決定（`ApprovalRoutePolicy`）は、ステップ定義が作成するテストダブルに替えます。協調するクラスの結果（「申請の検証は領収書が添付されていないため受け付けない」「承認ルートの決定の結果は 上長、部門長 である」など）は、シナリオの前提として記述します。協調するクラスの規則は、そのクラスの .feature で検証します。
- テストダブルは、ドメインサービスを継承し、`virtual` の処理（`Validate`、`Decide`）を上書きしたクラスとします。`SubmissionPolicyStub` と `ApprovalRoutePolicyStub` を `ExpenseClaimTestSteps` の中に置き、モックのライブラリは使用しません（CS-024）。
- 前提の経費申請は、Factory（`ExpenseClaimFactory`）で、状態、承認ルート、承認の記録を指定して作成します。
- ASP.NET Core と Entity Framework Core を起動しません。

### リポジトリの実装

- 公開されたメソッドごとに、実際のデータベース（メモリ上の SQLite）に対して検証します。ドメイン層のクラスと Entity Framework Core 用のクラスの変換を含めて、保存した内容を同じ内容で取得できることを確かめます。
- `RepositoryTestConfiguration` が、本番と同じ `Host.Config` の登録（`AddDomainFactories`、`AddInfrastructure`）を使用して、シナリオごとに依存性の注入とデータベースを構築します（CS-040）。`Program.cs` は実行しないため、サンプルの社員は登録されません。
- シナリオごとに別のデータベースを使用するため、シナリオの間でデータは共有されません（CS-037）。
- 保存と取得は、それぞれ別のスコープで実行し、データベースから読み直した内容を照合します。1つのスコープを使い続けると、取得が `ExpenseDbContext` の中のオブジェクトを返し、データベースに反映されていない誤りを検出できません。照合は、すべての項目について行います。
- ステップ定義は、保存する経費申請と、照合に使用する経費申請を、どちらも Factory で作成します。そのため、Factory の組み立ての誤りは、このシナリオでは検出できません。Factory の誤りは、ドメイン層の単体テストとインタラクターの結合テストで検出します（Java 版 D-094）。
- 検証しない事項は、CS-042 に記録します。

### インタラクター

- ドメイン層とリポジトリの実装は実物を使用し、データベースはメモリ上の SQLite を使用します。HTTP は通しません。
- `InteractorTestConfiguration` が、本番と同じ `Host.Config` の登録を使用し、時計だけを `TestClock` に替えて、シナリオごとに依存性の注入とデータベースを構築します（CS-052）。`Program.cs` は実行しないため、サンプルの社員は登録されません。
- テストの対象は、ユースケースのインターフェイスの型で取得します。トランザクションの範囲は、インタラクターが定めます。
- 前提の経費申請は、申請、承認、差戻しのユースケースを実行して作成します。前提の実行では例外を捕まえず、前提の失敗としてシナリオを止めます。
- 受け入れ基準のフローごとに、代表的な値で検証します。規則の細かい場合と境界値は、ドメイン層の単体テストで検証するため、繰り返しません。
- 結果は、操作の結果と、リポジトリから読み直した経費申請（「登録されている経費申請」）で照合します。操作の前の取得、ユースケースの実行、操作の後の取得は、それぞれ別のスコープで実行します。
- 検証しない事項は、CS-045、CS-048、CS-049 に記録します。

### コントローラ

- すべての層は実物を使用し、データベースはメモリ上の SQLite を使用します。サーバーは起動せず、要求は `Microsoft.AspNetCore.Mvc.Testing` のクライアントで送信します。
- `ControllerTestConfiguration` が、`Program.cs` を実行し、時計だけを `TestClock` に替えて、シナリオごとにアプリケーションの全体を起動します（CS-061）。起動の際にサンプルの社員が登録されるため、シナリオの開始の前に、経費申請と社員の表を空にします。
- 操作（もし）は業務の言葉で記述されています。パス、ヘッダー、要求の本文は、`presentation.md` に従って、ステップ定義が組み立てます。結果（ならば）は、応答の状態コード、ヘッダー、本文を照合します。本文の値は、JSON の値として比較します。
- 前提の経費申請は、ユースケースを直接実行して作成します（HTTP を通しません）。前提の実行では例外を捕まえず、前提の失敗としてシナリオを止めます。
- メソッドごとに、成功の応答と、失敗の応答の種類ごとに、代表的な場合で検証します。技術的な異常（ヘッダーの未指定、登録されていない社員、識別子の形式の誤り）も検証します。500 の応答は、MSTest のテストで検証します。

## 3. シナリオの書式

.feature は Java 版と同じ内容であり、次の書式で記述されています。

- 先頭に `# language: ja` を宣言します。
- 続くコメントに、テストの対象のクラス、検証の方針、規則の出典（要件定義の受け入れ基準と、設計の文書）、前提で作成する値の既定、シナリオにしない事柄とその理由を記述します。
- 業務処理のメソッドごとに、メソッドとの対応を示す区切りのコメントを置きます。メソッドの名前は、Java 版の表記です。

  ```
  # ── submit（申請する）の単体テストシナリオ ──
  ```

- 機能には、単体テストは `@unit`、結合テストは `@integration` のタグを付けます。
- インタラクターとコントローラのシナリオには、対応するフローの番号のタグ（`@REQ-1-B` など）を付けます。ドメイン層の単体テストのシナリオには付けません。フローとシナリオの対応は、要件定義「7. フローとシナリオの対応」に記述します。
- シナリオの名前は、条件と結果を読点で区切った形とします。

  | 形 | 例 |
  |---|---|
  | 〜の場合、〜になる | 操作する社員が申請者の上長の場合、役割は上長になる |
  | 〜すると、〜になる | 次の承認者が承認すると、承認ルートの次の承認者の承認待ちになる |
  | 〜の〜は、受け付けない | 申請者でない社員の再申請は、受け付けない |

- 観測できる振る舞いだけを記述し、画面の操作手順や内部の処理は記述しません。ただし、ドメイン層の単体テストのシナリオでは、協調するクラスをテストダブルに替えるため、協調するクラスの結果を前提として記述できます。

## 4. シナリオを作成する対象

シナリオの対象は、次のクラスです。

- 業務処理を持つクラス（経費申請、承認ルート、ドメインサービス、リポジトリの実装、インタラクター、コントローラ）
- 要件定義が定める値を保持するクラス（通知する文面を保持する `RejectionReason`）

次のクラスは、対象としません。これらの振る舞いは、使用する側のクラスのシナリオを通して検証されます。

- 値を保持するだけのクラス（`Money`、`EmployeeId`、`ExpenseClaimId`、`Employee`、`ExpenseClaimSnapshot`、列挙など）
- 対応する用語のない部品（ドメイン層の Factory、各層の Adapter など）

受け入れ基準の「文面を通知する」（REQ-1-E1 から REQ-1-E4）は、`RejectionReason.feature` で検証します。

## 5. ステップ定義

### 共通ステップと状態の共有

| 範囲 | 共通ステップ | 共有する状態 | 状態の共有の仕組み |
|---|---|---|---|
| 単体テスト | `CommonSteps` | `UnitScenarioContext` | Reqnroll の標準の機能。シナリオごとに作成し、ステップ定義のコンストラクタに渡す |
| インタラクターの結合テスト | `InteractorCommonSteps` | `InteractorScenarioContext` | 単体テストと同じ |

インタラクターの結合テストでは、複数の .feature で使用するステップと、前提のステップを `InteractorCommonSteps` に、1つの .feature だけで使用するもしとならばのステップを、それぞれの `TestSteps` に置きます。

リポジトリの実装の結合テストには、共通ステップを設けません。2つの .feature に、同じステップ文がないためです。シナリオの状態は、それぞれのステップ定義のクラスが保持します。`RepositoryTestConfiguration` は、Reqnroll の標準の機能で、シナリオごとに作成し、ステップ定義のコンストラクタに渡します。

プレゼンテーション層の結合テストにも、共通ステップを設けません。対象の .feature が1つであるためです。シナリオの状態は、`ExpenseClaimControllerTestSteps` が保持します。前提の経費申請を作成するステップは、`InteractorCommonSteps` にもありますが、テストのプロジェクトが異なるため、それぞれに置きます（CS-061）。

- ステップ定義のクラスには `[Binding]` を付けます。ステップの種別は、前提を `[Given]`、もしを `[When]`、ならばを `[Then]` とします。
- 同じプロジェクトのステップ定義は、すべての .feature で有効になります。同じプロジェクトの中で、同じステップ文のステップ定義を重複させません（CS-017）。
- ステップ定義には、業務の規則を記述しません。テストの対象の呼び出しと、結果の検証だけを行います。
- シナリオに記述のない項目（発生日、摘要、領収書の有無）には、申請が受け付けられる値を与えます。
- メソッド名は、対訳表の「ステップ定義」に従います。同じステップ文には、同じメソッド名を使用します。
- 結果の検証には、MSTest の `Assert` を使用します。

### ステップの値の変換

ステップの値の変換は、`Fullness.Expense.Tests.Common` にまとめ、単体テストと結合テストのステップ定義から同じ方法で使用します。

| クラス | 役割 |
|---|---|
| `ParameterTypes` | ステップ文のパラメータ型（{日付}、{金額}、{種別}、{状態} など）。`[StepArgumentTransformation]` で定義する。変換は `StepValueConverter` に任せる。 |
| `StepValueConverter` | ステップ文と表の値を、ドメインの値に変換する。`static` のメソッドだけを持つ。形式の誤りと不明な値は `ArgumentException` とする。日本語の名称と値の対応は、対訳表の「列挙の値」に従う。 |

今日の日付は、`TestClock` の `SetToday` で設定します（CS-046）。

項目と値を並べた2列の表は、`StepValueConverter` の `ToItems` で、項目の名前と値の対応に変換します。Reqnroll は表の1行目を見出しとして扱うため、1行目も項目に含めます。

変換のメソッドの名前は、`ToExpenseType` のように `To` で始めます（CS-029）。

## 6. MSTest のテスト

シナリオで扱わない次の検証は、MSTest のテストで行います。テストのクラスは、対象のクラスと同じ名前空間に置き、`<対象のクラス><検証の内容>Test` とします（CS-031）。`ValueEnumConsistencyTest` と `LayerDependencyTest` は、対象が1つのクラスではないため、Java 版と同じ名前とします。

| 検証 | 段階 | シナリオにしない理由 |
|---|---|---|
| 承認ルートの等価性（`ApprovalRouteEqualityTest`） | 2 | C# の `record` の仕様に対応するために定義した等価性の検証であり（CS-027）、業務の振る舞いではない。異なる承認ルートを等しくないと判定することは、シナリオでは検証されない。 |
| データベースへのアクセスの例外の変換（`EfExpenseClaimRepositoryExceptionTest`、`EfEmployeeRepositoryExceptionTest`） | 3 | データベースへのアクセスの失敗は、業務の振る舞いではなく、シナリオの前提として作成できない。 |
| 保存した後に例外が発生した場合の、変更の取り消し（`EfTransactionManagerRollbackTest`） | 4 | 保存の後に発生する例外は、業務の振る舞いではなく、シナリオの前提として作成できない。 |
| データの不整合の、システムの内部のエラーへの変換（`OperatorRoleFinderExceptionTest`） | 4 | データの不整合は、業務の振る舞いではなく、シナリオの前提として作成できない。 |
| 500 の応答（`ApiExceptionHandlerInternalErrorTest`） | 5 | 発生させるには、例外を差し込む必要がある。業務の振る舞いではない。 |
| OpenAPI の仕様と Swagger UI（`ExpenseClaimControllerOpenApiTest`） | 5 | 生成された仕様の内容の検証であり、業務の振る舞いではない。 |
| 要求の本文の形式（`ClaimContentRequestFormatTest`） | 5 | .NET の既定の動作との違いに対応するための検証であり（CS-057、CS-058）、業務の振る舞いではない。Java 版の .feature に、対応するシナリオがない。 |
| 層の依存（`LayerDependencyTest`） | 5 | ソースコードの構造の検証であり、業務の振る舞いではない。 |
| 列挙の値の一致（`ValueEnumConsistencyTest`） | 5 | プレゼンテーション層とドメイン層の列挙の値が、名前と順序ともに一致することの検証であり、業務の振る舞いではない。 |

### データベースへのアクセスの例外の変換

リポジトリの実装ごとに、次の3件を検証します。いずれも、`InternalException` が送出されることと、原因の例外を保持していることを確かめます。モックは使用せず、実物の SQLite で失敗を発生させます（CS-039）。

| 処理 | 発生させる失敗 | 発生させる方法 | 原因の例外 |
|---|---|---|---|
| `Save` | データベースへの反映の失敗 | `INSERT` を中断するトリガーを作成する | `DbUpdateException` |
| `Save` | 保存済みの内容の取得の失敗 | 表を削除する | `DbException` |
| `FindById` | 取得の失敗 | 表を削除する | `DbException` |

### 変更の取り消し

`EfTransactionManager` の `Execute` で、社員を保存した後に例外を送出し、例外がそのまま送出されることと、社員が登録されていないことを確かめます。インタラクターごとの使用漏れは検証しません（CS-045）。

### データの不整合

`OperatorRoleFinder` の `Find` で、操作する社員だけを登録し、申請者が登録されていない経費申請の役割を取得すると、`InternalException` が送出されることを確かめます。モックは使用しません（CS-051）。

### 500 の応答

参照するユースケースを、例外を送出するテストダブルに替え、`InternalException` と、扱っていない例外のそれぞれについて、次の事項を確かめます。モックのライブラリは使用しません。

- 応答の状態コードが 500、形式が Problem Details であり、本文が `title`、`status`、固定の文面の `detail` だけであること
- Error のレベルのログが1件だけ出力され、発生した例外を保持していること

### 要求の本文の形式

シナリオで扱わない形式のうち、.NET の既定の動作に戻すと結果が変わるものを検証します（CS-062）。

| 形式 | 結果 |
|---|---|
| 種別が、数値、数値の文字列、小文字、複数の名前の組み合わせである | 400 |
| 項目の名前の大文字と小文字が異なる | 400 |
| 摘要が空白だけである | 201 |

### OpenAPI の仕様と Swagger UI

`/v3/api-docs` の仕様について、7つの操作と応答の状態コード、ヘッダー `X-Employee-Id`、要求と応答の本文の型、例の値を検証します。`/swagger-ui.html` が、Swagger UI に転送されることも確かめます。

### 層の依存

検証する規則は、`architecture.md`「層の依存の検証」に従います。

## 7. ステップ定義を作成した際の確認

ステップ定義を作成した際は、対象の処理に誤りを入れて、対応するシナリオが失敗することを確かめます。

- 誤りは、リポジトリのファイルではなく、一時的なコピーに入れます。リポジトリには、誤りを入れません。
- 誤りは、1つずつ入れます。
- 検出されなかった誤りがある場合は、報告し、対応を開発者に確認します。

### アプリケーション層の確認の結果

段階4の完了の時点で、アプリケーション層、`EfTransactionManager`、`ClockConfiguration`、`ExpenseClaim` の再申請する処理に、35種類の誤りを入れました。`Fullness.Expense.Application.Tests` と `Fullness.Expense.Infrastructure.Tests` のテストで、28種類が検出され、次の7種類が検出されませんでした。

| 検出されなかった誤り | 種類 | 対応 |
|---|---|---|
| 承認のインタラクターだけ、トランザクションを使用しない | 1 | 検証しない（CS-045） |
| 種別を `Enum.Parse` だけで変換する | 1 | 検証しない（CS-048） |
| 本番の時計のタイムゾーンを UTC にする | 1 | 検証しない（CS-049） |
| 再申請する処理、取り下げる処理で、操作する社員の取得を省く | 2 | 結果が変わらないため、検証の対象としない（`application.md`「登録されていない社員」） |
| 再申請する処理で、摘要、領収書の有無を変更しない | 2 | シナリオを追加した。追加した後の確認では、2種類とも検出された（CS-032） |

### プレゼンテーション層の確認の結果

段階5の完了の時点で、プレゼンテーション層、`PresentationConfiguration`、`Program.cs` に、72種類の誤りを入れました。`Fullness.Expense.Presentation.Tests` のテストで、すべてが検出されました。

最初の確認では、次の誤りが検出されませんでした。

| 検出されなかった誤り | 種類 | 対応 |
|---|---|---|
| 列挙の変換を標準の変換に替える、空白だけの摘要を受け付けない、項目の名前の大文字と小文字を区別しない | 3 | `ClaimContentRequestFormatTest` を追加した（CS-062） |
| 要求の本文の例を加えない、操作する社員の例の値を誤る | 2 | `ExpenseClaimControllerOpenApiTest` に、例の値の検証を加えた（CS-062） |
| `/swagger-ui.html` の転送を、OpenAPI の仕様から除く指定を外す | 1 | 結果が変わらない不要な指定であったため、実装から除いた |

層の依存については、層の規則に違反する21種類の誤りと、規則の対象の名前空間を書き誤る1種類の誤りを入れ、すべてが、`LayerDependencyTest` またはビルドの失敗で検出されました。
