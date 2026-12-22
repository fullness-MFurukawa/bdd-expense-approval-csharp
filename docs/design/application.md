# アプリケーション層の設計

ユースケースの実行を記述します。クラス名、メソッド名は、対訳表（`../shared/glossary.md`）に従います。設計の判断は開発者が行い、AI はこの文書に従います。判断の理由は `decisions.md` に記録します。

## 1. 構成

アプリケーション層のクラスは、`Fullness.Expense.Application` の配下に、クラスの種類ごとに分けて配置します。

| 名前空間 | 内容 |
|---|---|
| `Application.UseCase` | ユースケースのインターフェイス |
| `Application.Command` | ユースケースの入力（Command） |
| `Application.Result` | ユースケースの出力（Result） |
| `Application.Adapter` | モデルの変換を担当する Adapter |
| `Application.Interactor` | ユースケースの実装であるインタラクターと、その共通の部品 |
| `Application.Transaction` | トランザクションの管理のインターフェイス（CS-043） |
| `Application.Exceptions` | ユースケースの結果を表す例外 |

アプリケーション層は、.NET の標準ライブラリ、ドメイン層、Shared だけに依存します。Entity Framework Core は参照しません。

プレゼンテーション層は、このうち `Application.UseCase`、`Application.Command`、`Application.Result`、`Application.Exceptions` だけを参照します（`architecture.md`「1. 層構成」）。

### ユースケース（`Application.UseCase`）

1つのユースケースに、1つのインターフェイスと1つのインタラクターを対応させます。要件定義のユースケース（REQ-1 から REQ-7）と、1対1で対応します。

| ユースケース | インターフェイス | インタラクター |
|---|---|---|
| REQ-1 経費を申請する | `ISubmitExpenseClaimUseCase` | `SubmitExpenseClaimInteractor` |
| REQ-2 経費申請を承認する | `IApproveExpenseClaimUseCase` | `ApproveExpenseClaimInteractor` |
| REQ-3 経費申請を差し戻す | `ISendBackExpenseClaimUseCase` | `SendBackExpenseClaimInteractor` |
| REQ-4 経費申請を修正して再申請する | `IResubmitExpenseClaimUseCase` | `ResubmitExpenseClaimInteractor` |
| REQ-5 経費申請を参照する | `IFindExpenseClaimUseCase` | `FindExpenseClaimInteractor` |
| REQ-6 経費申請を取り下げる | `IWithdrawExpenseClaimUseCase` | `WithdrawExpenseClaimInteractor` |
| REQ-7 経費申請を精算する | `ISettleExpenseClaimUseCase` | `SettleExpenseClaimInteractor` |

インターフェイスの処理は、Command を受け取り、Result を返す `Execute` の1つだけとします（`ExpenseClaimResult Execute(XxxExpenseClaimCommand command)`）。処理は、同期の処理とします（CS-026）。

### Command と Result（`Application.Command`、`Application.Result`）

Command と Result は `record` とし、値の保持だけを担当します。項目は標準の型（`string`、`long`、`DateOnly`、`bool`、`Guid`、`IReadOnlyList<string>`）とし、ドメイン層の型を使用しません。

| 名前空間 | クラス | 項目 |
|---|---|---|
| `Application.Command` | `SubmitExpenseClaimCommand` | 操作する社員の識別子（`OperatorId`）、経費申請の内容（`Content`） |
| | `ApproveExpenseClaimCommand`、`SendBackExpenseClaimCommand`、`WithdrawExpenseClaimCommand`、`SettleExpenseClaimCommand` | 経費申請の識別子（`ClaimId`）、操作する社員の識別子 |
| | `ResubmitExpenseClaimCommand` | 経費申請の識別子、操作する社員の識別子、経費申請の内容 |
| | `FindExpenseClaimCommand` | 経費申請の識別子 |
| | `ClaimContent` | 経費申請の内容（種別、金額、発生日、摘要、領収書の有無）。申請と再申請の Command の一部とする |
| `Application.Result` | `ExpenseClaimResult` | 経費申請の識別子、申請者、種別、金額、発生日、摘要、領収書の有無、状態、承認ルート、次の承認者（いない場合は `null`）。すべてのユースケースで共有する |

種別、状態、役割は、列挙の値の名前（`PendingApproval` の形の文字列）で表します。申請 API の `PENDING_APPROVAL` の形への変換は、プレゼンテーション層が行います（CS-013、CS-022）。

`ExpenseClaimResult` の `record` の等価性は、承認ルートを参照で比較します。Result どうしを比較する処理はないため、等価性は定義し直しません。

### Adapter（`Application.Adapter`）

Adapter は、Shared の `IAdapter` を実装します。

| クラス | 変換 |
|---|---|
| `ClaimContentAdapter` | Command の経費申請の内容（`ClaimContent`）を、ドメイン層の型で保持する `ClaimContentValues` に変換する |
| `ExpenseClaimResultAdapter` | 経費申請（`ExpenseClaim`）を、`ExpenseClaimResult` に変換する |

`ClaimContentValues` は、`ClaimContentAdapter` の変換先の `record` です。項目は `ClaimContent` と同じで、型はドメイン層の型（`ExpenseType`、`Money` など）です。

`ClaimContentAdapter` は、種別に、定義された名前だけを受け付けます。それ以外の値（数値の文字列、複数の名前の組み合わせなど）は、`ArgumentException` とします（CS-048）。規程にない種別を利用者が指定した場合の扱い（REQ-1-E5）は、プレゼンテーション層が担当します。

経費申請の識別子と社員の識別子は、インタラクターが値オブジェクトのコンストラクタで作成します。

### 例外（`Application.Exceptions`）

| クラス | 責務 |
|---|---|
| `ExpenseClaimNotFoundException` | 経費申請が存在しない（REQ-5-E1）。ユースケースの結果の一部である |

### インタラクター（`Application.Interactor`）

インタラクターは、ドメイン層の呼び出しの順序を制御し、トランザクションを管理します。それぞれ、必要なものだけをコンストラクタで受け取ります。

| インタラクター | 受け取るもの |
|---|---|
| `SubmitExpenseClaimInteractor` | `ITransactionManager`、`OperatorFinder`、`IExpenseClaimRepository`、`SubmissionPolicy`、`ApprovalRoutePolicy`、`TimeProvider`、`ClaimContentAdapter`、`ExpenseClaimResultAdapter` |
| `ApproveExpenseClaimInteractor` | `ITransactionManager`、`ExpenseClaimFinder`、`OperatorRoleFinder`、`IExpenseClaimRepository`、`ExpenseClaimResultAdapter` |
| `SendBackExpenseClaimInteractor` | `ApproveExpenseClaimInteractor` と同じ |
| `ResubmitExpenseClaimInteractor` | `ITransactionManager`、`ExpenseClaimFinder`、`OperatorFinder`、`IExpenseClaimRepository`、`SubmissionPolicy`、`ApprovalRoutePolicy`、`TimeProvider`、`ClaimContentAdapter`、`ExpenseClaimResultAdapter` |
| `FindExpenseClaimInteractor` | `ExpenseClaimFinder`、`ExpenseClaimResultAdapter` |
| `WithdrawExpenseClaimInteractor` | `ITransactionManager`、`ExpenseClaimFinder`、`OperatorFinder`、`IExpenseClaimRepository`、`ExpenseClaimResultAdapter` |
| `SettleExpenseClaimInteractor` | `ApproveExpenseClaimInteractor` と同じ |

### 共通の部品（`Application.Interactor`）

複数のインタラクターで共通の処理は、共通の部品とします。共通の部品は、呼び出したインタラクターのトランザクションの中で実行します。クラスは `public` としますが、使用するのはインタラクターだけとします（CS-047）。

| クラス | 処理 | 責務 | 受け取るもの |
|---|---|---|---|
| `ExpenseClaimFinder` | `Find(ExpenseClaimId)` | 経費申請の取得 | `IExpenseClaimRepository` |
| `OperatorFinder` | `Find(EmployeeId)` | 操作する社員の取得 | `IEmployeeRepository` |
| `OperatorRoleFinder` | `Find(ExpenseClaim, EmployeeId)` | 操作する社員の役割の取得。役割の判定は、ドメインサービスの `ApproverRoleResolver` が行う | `OperatorFinder`、`IEmployeeRepository`、`ApproverRoleResolver` |

今日の日付の取得は、共通の部品にしません。申請と再申請のインタラクターが、それぞれ時計を受け取ります。

### 依存性の注入

依存性の注入への登録は、`Host.Config` が行います（CS-050）。

| 設定のクラス | 登録するもの | 有効期間 |
|---|---|---|
| `DomainServiceConfiguration`（`AddDomainServices`） | `[DomainService]` の付いたクラス。属性をもとに、クラスの型で登録する（CS-023） | シングルトン |
| `ApplicationConfiguration`（`AddApplication`） | 2つの Adapter | シングルトン |
| | 7つのインタラクター（ユースケースのインターフェイスの型で登録する）、3つの共通の部品 | スコープ |
| `ClockConfiguration`（`AddClock`） | 時計（`TimeProvider`） | シングルトン |

`ITransactionManager` の実装は、`InfrastructureConfiguration` が登録します（`infrastructure.md`「依存性の注入」）。

## 2. ユースケースの実行

| ユースケース | インタラクター | 手順 |
|---|---|---|
| REQ-1 申請する | `SubmitExpenseClaimInteractor` | 操作する社員を取得する。今日の日付を時計から取得し、申請日として `ExpenseClaim.Submit` を呼び出す。保存する。 |
| REQ-2 承認する | `ApproveExpenseClaimInteractor` | 経費申請を取得する。操作する社員の役割を取得する。役割があれば `Approve` を呼び出し、保存する。 |
| REQ-3 差し戻す | `SendBackExpenseClaimInteractor` | 承認すると同じ手順で、`SendBack` を呼び出す。 |
| REQ-4 修正して再申請する | `ResubmitExpenseClaimInteractor` | 経費申請を取得する。操作する社員を取得する。今日の日付を再申請の日として、操作する社員の識別子とともに `Resubmit` を呼び出す。保存する。 |
| REQ-5 参照する | `FindExpenseClaimInteractor` | 経費申請を取得する。 |
| REQ-6 取り下げる | `WithdrawExpenseClaimInteractor` | 経費申請を取得する。操作する社員を取得する。操作する社員の識別子を指定して `Withdraw` を呼び出す。保存する。 |
| REQ-7 精算する | `SettleExpenseClaimInteractor` | 承認すると同じ手順で、`Settle` を呼び出す。 |

いずれの処理も、処理の後の経費申請を `ExpenseClaimResultAdapter` で `ExpenseClaimResult` に変換して返します。経費申請の取得は、操作する社員の取得より先に行います。経費申請が存在しない場合は、操作する社員にかかわらず、経費申請が存在しないとします。

### 経費申請の取得

`ExpenseClaimFinder` が、識別子で取得します。存在しない場合は、`ExpenseClaimNotFoundException` を送出します。

### 操作する社員の役割

承認する、差し戻す、精算する処理では、`OperatorRoleFinder` が、操作する社員と申請者を取得し、役割の判定（`ApproverRoleResolver.Resolve`）を呼び出します。判定の順序は、`domain.md`「承認者の表現」に従います。

役割なしの場合は、経費申請の処理を呼び出さずに、`OperationNotAllowedException` を送出します。

### 登録されていない社員

`OperatorFinder` は、操作する社員が登録されていない場合に、`OperationNotAllowedException` を送出します。申請する処理で、申請者が登録されていない場合も同じです。

再申請する処理と取り下げる処理では、経費申請の処理が、操作する社員が申請者本人であるかを確かめます。そのため、操作する社員の取得を省いても、結果は変わりません。それでも、すべてのインタラクターで処理を揃えるために取得します（Java 版 D-086）。

### 申請者が登録されていない経費申請

承認する、差し戻す、精算する処理で、経費申請の申請者が社員として登録されていない場合は、データの不整合として、`OperatorRoleFinder` が `InternalException` を送出します。申請する処理で申請者の登録を確かめるため、通常の操作では生じません。MSTest のテストで検証します（CS-051）。

### トランザクション

経費申請を変更する6つのインタラクターは、取得から保存までの処理を、`ITransactionManager` の `Execute` で囲みます（CS-043）。

- 処理が正常に終わった場合は、コミットする。
- 処理が例外を送出した場合は、コミットせずに取り消し、例外をそのまま送出する。`Save` の後に例外が発生した場合も、登録されている経費申請は変わらない。
- 取得と保存を同じトランザクションに含めることで、同じ経費申請に対する並行した操作は、順に実行される。後の操作は、先の操作の結果をもとに判定する。

インタラクターから、別のインタラクターを呼び出しません。トランザクションの中で、別のトランザクションは開始できません。

参照する処理（`FindExpenseClaimInteractor`）は、トランザクションを使用しません（CS-044）。

### 今日の日付

今日の日付は、.NET の標準の `TimeProvider` から、`GetLocalNow` で取得します。`ClockConfiguration` が登録する `TimeProvider` は、タイムゾーンを `Asia/Tokyo` に固定し、サーバーの既定のタイムゾーンには依存させません（CS-046）。結合テストでは、日付を設定できる `TestClock` に替えます。
