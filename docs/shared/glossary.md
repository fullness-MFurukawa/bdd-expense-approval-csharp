# 対訳表

ユビキタス言語の用語と、実装名の対応を定めます。クラス名、属性名、メソッド名、列挙の値は、この表に従って記述します。表に無い名前が必要になった場合は、名前を付ける前に確認してください。

用語の意味は、ユビキタス言語（`ubiquitous-language.md`）に記述し、この文書には記述しません。ユビキタス言語は、Java 版と同じ内容に保ちます。

「ユビキタス言語」の列には、ユビキタス言語の用語を記述します。この列の「—」は、実装のために設けた名前で、対応する用語がないことを表します。「C#」の列には、このプロジェクトでの実装名を記述します。「備考」の列には、実装に関する事項（型の扱い、処理の委譲、対応するフローなど）だけを記述します。

## ドメインモデル

ドメイン層（`Fullness.Expense.Domain`）のクラスは、エンティティと値オブジェクト、Factory の実装と組み立ての元になる値を `Model` に、ドメインサービスと `DomainServiceAttribute` を `Service` に、Factory のインターフェイスと `DomainFactoryAttribute` を `Factory` に、リポジトリのインターフェイスを `Repository` に、例外を `Exceptions` に配置します。

| ユビキタス言語 | 分類 | C# | 備考 |
|---|---|---|---|
| 経費申請 | エンティティ（集約ルート） | `ExpenseClaim` | 申請の内容、状態、承認ルート、承認の記録を保持する。 |
| 金額 | 値オブジェクト | `Money` | 円単位の整数を保持する。下限の検証は行わない（申請の検証で扱う）。 |
| 経費の種別 | 値オブジェクト（列挙） | `ExpenseType` | |
| 経費申請の状態 | 値オブジェクト（列挙） | `ClaimStatus` | |
| 承認者の役割 | 値オブジェクト（列挙） | `ApproverRole` | |
| 承認ルート | 値オブジェクト | `ApprovalRoute` | 役割の並びを、順序を含めて比較する等価性を定義する。CS-027 |
| 承認ルートの決定 | ドメインサービス | `ApprovalRoutePolicy` | |
| 申請の検証 | ドメインサービス | `SubmissionPolicy` | |
| 受け付けない理由 | 値オブジェクト | `RejectionReason` | 名前と、通知する文面を保持するクラス。値は4つだけとする。CS-021 |
| 社員の識別子 | 値オブジェクト | `EmployeeId` | |
| 経費申請の識別子 | 値オブジェクト | `ExpenseClaimId` | `Guid` を保持する。 |
| 社員 | エンティティ | `Employee` | `record` とする。経費精算と同じ領域に置くのは、サンプルとしての簡略化である。 |
| 役割の判定 | ドメインサービス | `ApproverRoleResolver` | |
| — | リポジトリ | `IExpenseClaimRepository` | インターフェイス。実装はインフラストラクチャ層に置く。実装のために設けた。対応する用語はない。 |
| — | リポジトリ | `IEmployeeRepository` | インターフェイス。実装はインフラストラクチャ層に置く。実装のために設けた。対応する用語はない。 |
| — | 属性 | `DomainServiceAttribute` | ドメインサービスに `[DomainService]` として付ける。ASP.NET Core に依存しない。実装のために設けた。対応する用語はない。CS-023 |
| — | 属性 | `DomainFactoryAttribute` | Factory の実装に `[DomainFactory]` として付ける。ASP.NET Core に依存しない。実装のために設けた。対応する用語はない。CS-023 |
| — | Factory | `IFactory` | インターフェイス。組み立ての元になる値 `S` から集約 `T` を組み立てる（`Create`）。実装のために設けた。対応する用語はない。 |
| — | Factory | `ExpenseClaimFactory` | `IFactory<ExpenseClaimSnapshot, ExpenseClaim>` の実装。経費申請を組み立てるだけとし、検証と承認ルートの決定は行わない。実装のために設けた。対応する用語はない。CS-025 |
| — | 値 | `ExpenseClaimSnapshot` | `record`。経費申請の組み立ての元になる値。値を保持するだけとする。実装のために設けた。対応する用語はない。 |

## 列挙の値

`RejectionReason` の値は、列挙ではなく、クラスの `static readonly` のフィールドです（CS-021）。

| ユビキタス言語 | 所属 | C# |
|---|---|---|
| 交通費 | `ExpenseType` | `Transportation` |
| 会議費 | `ExpenseType` | `Meeting` |
| 備品 | `ExpenseType` | `Equipment` |
| 交際費 | `ExpenseType` | `Entertainment` |
| 承認待ち | `ClaimStatus` | `PendingApproval` |
| 差戻し | `ClaimStatus` | `Returned` |
| 承認済み | `ClaimStatus` | `Approved` |
| 精算済み | `ClaimStatus` | `Settled` |
| 取下げ済み | `ClaimStatus` | `Withdrawn` |
| 上長 | `ApproverRole` | `Supervisor` |
| 部門長 | `ApproverRole` | `DepartmentHead` |
| 経理 | `ApproverRole` | `Accounting` |
| 金額が下限に満たない | `RejectionReason` | `AmountBelowMinimum` |
| 発生日が未来の日付である | `RejectionReason` | `IncurredDateInFuture` |
| 申請期限を過ぎている | `RejectionReason` | `DeadlinePassed` |
| 領収書が添付されていない | `RejectionReason` | `ReceiptRequired` |

申請 API での表記（`PENDING_APPROVAL` の形）への変換は、プレゼンテーション層が行います（CS-013、CS-022、CS-057）。

## 属性

属性は、プロパティとします。

| ユビキタス言語 | 所属 | C# | 型 | 備考 |
|---|---|---|---|---|
| 経費申請の識別子 | `ExpenseClaim` | `Id` | `ExpenseClaimId` | |
| 申請者 | `ExpenseClaim` | `ApplicantId` | `EmployeeId` | |
| 種別 | `ExpenseClaim` | `Type` | `ExpenseType` | |
| 金額 | `ExpenseClaim` | `Amount` | `Money` | |
| 発生日 | `ExpenseClaim` | `IncurredOn` | `DateOnly` | |
| 摘要 | `ExpenseClaim` | `Description` | `string` | |
| 領収書の有無 | `ExpenseClaim` | `ReceiptAttached` | `bool` | |
| 状態 | `ExpenseClaim` | `Status` | `ClaimStatus` | |
| 承認ルート | `ExpenseClaim` | `ApprovalRoute` | `ApprovalRoute` | |
| 承認の記録 | `ExpenseClaim` | `ApprovedRoles` | `IReadOnlyList<ApproverRole>` | 承認の順序で保持する。複製を返す。 |
| 社員の識別子 | `Employee` | `Id` | `EmployeeId` | |
| 上長 | `Employee` | `SupervisorId` | `EmployeeId?` | 上長である社員の識別子を保持する。上長がいない場合は `null` とする。 |
| 部門長 | `Employee` | `DepartmentHeadId` | `EmployeeId?` | 部門長である社員の識別子を保持する。部門長がいない場合は `null` とする。 |
| 経理部門の担当者 | `Employee` | `AccountingStaff` | `bool` | 経理部門の担当者であるかどうかを保持する。 |
| — | `ExpenseClaimId` | `Value` | `Guid` | 実装のために設けた。対応する用語はない。 |
| — | `Money` | `Value` | `long` | 実装のために設けた。対応する用語はない。 |
| — | `EmployeeId` | `Value` | `string` | 実装のために設けた。対応する用語はない。 |
| — | `ApprovalRoute` | `Roles` | `IReadOnlyList<ApproverRole>` | 承認の順序で保持する。実装のために設けた。対応する用語はない。 |
| 文面 | `RejectionReason` | `Message` | `string` | 要件定義の REQ-1-E1 から REQ-1-E4 の受け入れ基準の文面と、一字一句一致させる。 |
| — | `RejectionReason` | `Name` | `string` | 受け付けない理由の名前（`ReceiptRequired` など）。実装のために設けた。対応する用語はない。 |
| 受け付けない理由 | `ClaimRejectedException` | `Reason` | `RejectionReason` | |
| — | `ClaimRejectedException` | `ReasonName` | `string` | 受け付けない理由の名前。プレゼンテーション層が、`RejectionReason` を参照せずに失敗の応答を作成するために使用する。実装のために設けた。対応する用語はない。CS-022 |

`ExpenseClaimSnapshot` の項目は、`ExpenseClaim` の属性と同じ名前と型とします。

## 処理

| ユビキタス言語 | 所属 | C# | 引数と戻り値 | 備考 |
|---|---|---|---|---|
| 申請する | `ExpenseClaim` | `Submit` | 引数は、申請者、種別、金額、発生日、摘要、領収書の有無、申請日、申請の検証（`SubmissionPolicy`）、承認ルートの決定（`ApprovalRoutePolicy`）。戻り値は、承認待ちの `ExpenseClaim`。 | `static`。経費申請を生成する処理である。経費申請の識別子は、この処理の中で生成する。REQ-1 |
| 承認する | `ExpenseClaim` | `Approve` | 引数は、操作する承認者の役割（`ApproverRole`）。 | REQ-2 |
| 差し戻す | `ExpenseClaim` | `SendBack` | 引数は、操作する承認者の役割（`ApproverRole`）。 | REQ-3 |
| 修正して再申請する | `ExpenseClaim` | `Resubmit` | 引数は、操作する社員（`EmployeeId`）、修正後の種別、金額、発生日、摘要、領収書の有無、再申請の日、申請の検証（`SubmissionPolicy`）、承認ルートの決定（`ApprovalRoutePolicy`）。 | REQ-4 |
| 取り下げる | `ExpenseClaim` | `Withdraw` | 引数は、操作する社員（`EmployeeId`）。 | REQ-6 |
| 精算する | `ExpenseClaim` | `Settle` | 引数は、操作する承認者の役割（`ApproverRole`）。 | REQ-7 |
| 次の承認者 | `ExpenseClaim` | `NextApprover` | 戻り値は `ApproverRole?`。次の承認者がいない場合は `null`。 | REQ-2、REQ-5 |
| 承認ルートの決定 | `ApprovalRoutePolicy` | `Decide` | 引数は、種別（`ExpenseType`）、金額（`Money`）。戻り値は `ApprovalRoute`。 | `virtual`。REQ-1-B、REQ-1-A1 から REQ-1-A3、REQ-4-A1。基準額はこのクラスにまとめる。 |
| 申請の検証 | `SubmissionPolicy` | `Validate` | 引数は、金額（`Money`）、発生日（`DateOnly`）、領収書の有無（`bool`）、申請日（`DateOnly`）。戻り値はなし。受け付けない場合は `ClaimRejectedException` を送出する。 | `virtual`。REQ-1-E1 から REQ-1-E4、REQ-4-E3。検証の順序はこのクラスにまとめる。 |
| 次の承認者 | `ApprovalRoute` | `NextApprover` | 引数は、承認の記録（`IReadOnlyList<ApproverRole>`）。戻り値は `ApproverRole?`。承認ルートのすべての役割が承認した場合は `null`。 | REQ-2。`ExpenseClaim.NextApprover` は、この処理に委ねる。 |
| 役割の判定 | `ApproverRoleResolver` | `Resolve` | 引数は、操作する社員（`Employee`）、申請者（`Employee`）。戻り値は `ApproverRole?`。`null` は役割なしを表す。 | 判定の順序は、要件定義「6. 制約と前提」に従う。 |
| — | `Money` | `IsGreaterThan` | 引数は、比べる金額（`Money`）。戻り値は `bool`。 | 基準額との比較に使用する。「以下」は、この結果の否定で表す。実装のために設けた。対応する用語はない。 |
| — | `ExpenseClaimId` | `Generate` | 戻り値は、新しい `ExpenseClaimId`。 | `static`。`Guid` を生成する。実装のために設けた。対応する用語はない。 |
| — | `IFactory` | `Create` | 引数は、組み立ての元になる値。戻り値は、組み立てた集約。 | 実装のために設けた。対応する用語はない。 |
| — | `IExpenseClaimRepository` | `Save` | 引数は、`ExpenseClaim`。 | 実装のために設けた。対応する用語はない。 |
| — | `IExpenseClaimRepository` | `FindById` | 引数は、`ExpenseClaimId`。戻り値は `ExpenseClaim?`。 | 実装のために設けた。対応する用語はない。 |
| — | `IEmployeeRepository` | `Save` | 引数は、`Employee`。 | サンプルの社員と、テストの社員の登録に使用する。実装のために設けた。対応する用語はない。 |
| — | `IEmployeeRepository` | `FindById` | 引数は、`EmployeeId`。戻り値は `Employee?`。 | 実装のために設けた。対応する用語はない。 |

## 例外

| ユビキタス言語 | C# | 備考 |
|---|---|---|
| 申請を受け付けない | `ClaimRejectedException` | 受け付けない理由（`RejectionReason`）を保持する。 |
| 操作を受け付けない | `OperationNotAllowedException` | 文面は保持しない。 |
| 経費申請が存在しない | `ExpenseClaimNotFoundException` | アプリケーション層（`Application.Exceptions`）に置く。REQ-5-E1 |
| — | `InternalException` | システムの内部のエラー（データベースへのアクセスの失敗、データの不整合）。層に属さない共通のプロジェクト（`Shared.Exceptions`）に置く。業務上の失敗とは区別する。原因の例外を保持する。実装のために設けた。対応する用語はない。CS-038 |

## アプリケーション層

アプリケーション層（`Fullness.Expense.Application`）のクラスは、ユースケースのインターフェイスを `UseCase` に、入力を `Command` に、出力を `Result` に、モデルの変換を担当する Adapter を `Adapter` に、ユースケースの実装と共通の部品を `Interactor` に、トランザクションの管理のインターフェイスを `Transaction` に、例外を `Exceptions` に配置します。

| ユビキタス言語 | C# | 備考 |
|---|---|---|
| — | `ISubmitExpenseClaimUseCase` | 申請するユースケースのインターフェイス。実装のために設けた。対応する用語はない。REQ-1 |
| — | `IApproveExpenseClaimUseCase` | 承認するユースケースのインターフェイス。実装のために設けた。対応する用語はない。REQ-2 |
| — | `ISendBackExpenseClaimUseCase` | 差し戻すユースケースのインターフェイス。実装のために設けた。対応する用語はない。REQ-3 |
| — | `IResubmitExpenseClaimUseCase` | 修正して再申請するユースケースのインターフェイス。実装のために設けた。対応する用語はない。REQ-4 |
| — | `IFindExpenseClaimUseCase` | 参照するユースケースのインターフェイス。実装のために設けた。対応する用語はない。REQ-5 |
| — | `IWithdrawExpenseClaimUseCase` | 取り下げるユースケースのインターフェイス。実装のために設けた。対応する用語はない。REQ-6 |
| — | `ISettleExpenseClaimUseCase` | 精算するユースケースのインターフェイス。実装のために設けた。対応する用語はない。REQ-7 |
| — | `SubmitExpenseClaimInteractor` など | 各ユースケースの実装。名前は、インターフェイスの名前から `I` を除き、`UseCase` を `Interactor` に替えたもの。実装のために設けた。対応する用語はない。 |
| 申請する | `ISubmitExpenseClaimUseCase.Execute` | 引数は `SubmitExpenseClaimCommand`。戻り値は `ExpenseClaimResult`。 |
| 承認する | `IApproveExpenseClaimUseCase.Execute` | 引数は `ApproveExpenseClaimCommand`。戻り値は `ExpenseClaimResult`。 |
| 差し戻す | `ISendBackExpenseClaimUseCase.Execute` | 引数は `SendBackExpenseClaimCommand`。戻り値は `ExpenseClaimResult`。 |
| 修正して再申請する | `IResubmitExpenseClaimUseCase.Execute` | 引数は `ResubmitExpenseClaimCommand`。戻り値は `ExpenseClaimResult`。 |
| 参照する | `IFindExpenseClaimUseCase.Execute` | 引数は `FindExpenseClaimCommand`。戻り値は `ExpenseClaimResult`。 |
| 取り下げる | `IWithdrawExpenseClaimUseCase.Execute` | 引数は `WithdrawExpenseClaimCommand`。戻り値は `ExpenseClaimResult`。 |
| 精算する | `ISettleExpenseClaimUseCase.Execute` | 引数は `SettleExpenseClaimCommand`。戻り値は `ExpenseClaimResult`。 |
| — | `ExpenseClaimFinder` | インタラクターの共通の部品。経費申請を取得する（`Find`）。存在しなければ `ExpenseClaimNotFoundException`。実装のために設けた。対応する用語はない。CS-047 |
| — | `OperatorFinder` | インタラクターの共通の部品。操作する社員を取得する（`Find`）。登録されていなければ `OperationNotAllowedException`。実装のために設けた。対応する用語はない。CS-047 |
| — | `OperatorRoleFinder` | インタラクターの共通の部品。操作する社員の役割を取得する（`Find`）。判定は `ApproverRoleResolver` が行う。役割なしなら `OperationNotAllowedException`、申請者が登録されていなければ `InternalException`。実装のために設けた。対応する用語はない。CS-047 |
| — | `ITransactionManager` | トランザクションの中で処理を実行する（`Execute`）インターフェイス。実装はインフラストラクチャ層に置く。実装のために設けた。対応する用語はない。CS-043 |
| 経費申請の内容 | `ClaimContent` | `record`。種別（`Type`。列挙の値の名前）、金額（`Amount`）、発生日（`IncurredOn`）、摘要（`Description`）、領収書の有無（`ReceiptAttached`）を、標準の型で保持する。申請と再申請の Command の一部とする。 |
| — | `SubmitExpenseClaimCommand` | `record`。申請するユースケースの入力。操作する社員の識別子（`OperatorId`）、経費申請の内容（`Content`）。実装のために設けた。対応する用語はない。 |
| — | `ApproveExpenseClaimCommand` | `record`。承認するユースケースの入力。経費申請の識別子、操作する社員の識別子。実装のために設けた。対応する用語はない。 |
| — | `SendBackExpenseClaimCommand` | `record`。差し戻すユースケースの入力。経費申請の識別子、操作する社員の識別子。実装のために設けた。対応する用語はない。 |
| — | `ResubmitExpenseClaimCommand` | `record`。修正して再申請するユースケースの入力。経費申請の識別子（`ClaimId`）、操作する社員の識別子、経費申請の内容。実装のために設けた。対応する用語はない。 |
| — | `FindExpenseClaimCommand` | `record`。参照するユースケースの入力。経費申請の識別子。実装のために設けた。対応する用語はない。 |
| — | `WithdrawExpenseClaimCommand` | `record`。取り下げるユースケースの入力。経費申請の識別子、操作する社員の識別子。実装のために設けた。対応する用語はない。 |
| — | `SettleExpenseClaimCommand` | `record`。精算するユースケースの入力。経費申請の識別子、操作する社員の識別子。実装のために設けた。対応する用語はない。 |
| — | `ExpenseClaimResult` | `record`。ユースケースの結果。すべてのユースケースで共有する。項目は、`ExpenseClaim` の属性（承認の記録を除く）と同じ名前とし、次の承認者（`NextApprover`）を加える。種別、状態、役割は列挙の値の名前で、次の承認者がいない場合は `null` で表す。実装のために設けた。対応する用語はない。 |
| — | `ClaimContentAdapter` | `IAdapter<ClaimContent, ClaimContentValues>` の実装。種別は、定義された名前だけを受け付ける。実装のために設けた。対応する用語はない。CS-048 |
| — | `ClaimContentValues` | `record`。経費申請の内容を、ドメイン層の型で保持する。`ClaimContentAdapter` の変換先。実装のために設けた。対応する用語はない。 |
| — | `ExpenseClaimResultAdapter` | `IAdapter<ExpenseClaim, ExpenseClaimResult>` の実装。実装のために設けた。対応する用語はない。 |

## インフラストラクチャ層

インフラストラクチャ層（`Fullness.Expense.Infrastructure`）のクラスは、Adapter を `Adapter` に、Entity Framework Core 用のクラスを `Entity` に、`ExpenseDbContext` とリポジトリの実装を `Repository` に、`EfTransactionManager` を `Transaction` に、`SampleEmployeeLoader` を `Initializer` に配置します。

| ユビキタス言語 | C# | 備考 |
|---|---|---|
| — | `ExpenseClaimEntityAdapter` | `ExpenseClaim` と `ExpenseClaimEntity` を相互に変換する。`IBidirectionalAdapter` を実装する。復元は、`ExpenseClaimSnapshot` を作成し、Factory（`Create`）で行う。Factory はインターフェイスの型で受け取る。実装のために設けた。対応する用語はない。 |
| — | `EmployeeEntityAdapter` | `Employee` と `EmployeeEntity` を相互に変換する。`IBidirectionalAdapter` を実装する。実装のために設けた。対応する用語はない。 |
| — | `ExpenseClaimEntity` | 経費申請を保存する Entity Framework Core 用のクラス。値の保持だけを担当する。実装のために設けた。対応する用語はない。 |
| — | `ApproverRoleEntity` | 承認ルートと承認の記録の1件を保存する Entity Framework Core 用のクラス。順序（`OrderIndex`）と、承認者の役割（`Role`）を保持する。値の保持だけを担当する。実装のために設けた。対応する用語はない。CS-034 |
| — | `EmployeeEntity` | 社員を保存する Entity Framework Core 用のクラス。値の保持だけを担当する。実装のために設けた。対応する用語はない。 |
| — | `ExpenseDbContext` | Entity Framework Core 用のクラスと、表の対応づけを定める。経費申請（`ExpenseClaims`）と社員（`Employees`）を扱う。実装のために設けた。対応する用語はない。CS-035 |
| — | `EfExpenseClaimRepository` | `IExpenseClaimRepository` の実装。実装のために設けた。対応する用語はない。CS-012 |
| — | `EfEmployeeRepository` | `IEmployeeRepository` の実装。実装のために設けた。対応する用語はない。CS-012 |
| — | `EfTransactionManager` | `ITransactionManager` の実装。`ExpenseDbContext` のトランザクションの中で、処理を実行する。実装のために設けた。対応する用語はない。CS-043 |
| — | `SampleEmployeeLoader` | 起動の際に、サンプルの社員を登録する（`Load`）。実装のために設けた。対応する用語はない。CS-041 |

`ExpenseClaimEntity` と `EmployeeEntity` の項目は、`ExpenseClaim` と `Employee` の属性と同じ名前とします。

## プレゼンテーション層

プレゼンテーション層（`Fullness.Expense.Presentation`）のクラスは、`ExpenseClaimController` と `ExpenseClaimApiFilter` を `Controller` に、`ClaimContentRequest` を `Request` に、`ExpenseClaimResponse` を `Response` に、モデルの変換を担当する Adapter を `Adapter` に、要求と応答の本文で使用する列挙と、その表記を変換するクラスを `Value` に、失敗の応答を作成するクラスを `Handler` に配置します。

| ユビキタス言語 | C# | 備考 |
|---|---|---|
| — | `ExpenseClaimController` | 申請 API。`partial` のクラスとし、OpenAPI の説明を `ExpenseClaimController.OpenApi.cs` に分ける。実装のために設けた。対応する用語はない。CS-055 |
| 申請する | `ExpenseClaimController.Submit` | REQ-1 |
| 承認する | `ExpenseClaimController.Approve` | REQ-2 |
| 差し戻す | `ExpenseClaimController.SendBack` | REQ-3 |
| 修正して再申請する | `ExpenseClaimController.Resubmit` | REQ-4 |
| 参照する | `ExpenseClaimController.Find` | REQ-5 |
| 取り下げる | `ExpenseClaimController.Withdraw` | REQ-6 |
| 精算する | `ExpenseClaimController.Settle` | REQ-7 |
| — | `ExpenseClaimApiFilter` | OpenAPI の属性で記述できない説明を、仕様に加える。実装のために設けた。対応する用語はない。CS-055 |
| 経費申請の内容 | `ClaimContentRequest` | `record`。申請と再申請の要求の本文。項目の名前は `ClaimContent` と同じ。値の保持だけを担当する。CS-058 |
| — | `ExpenseClaimResponse` | `record`。応答の本文。項目の名前は `ExpenseClaimResult` と同じ。値の保持だけを担当する。実装のために設けた。対応する用語はない。 |
| — | `ClaimContentRequestAdapter` | `IAdapter<ClaimContentRequest, ClaimContent>` の実装。実装のために設けた。対応する用語はない。 |
| — | `ExpenseClaimResponseAdapter` | `IAdapter<ExpenseClaimResult, ExpenseClaimResponse>` の実装。実装のために設けた。対応する用語はない。 |
| 種別 | `ExpenseTypeValue` | 列挙。要求と応答の本文の種別。値の名前と順序は `ExpenseType` と同じ。 |
| 経費申請の状態 | `ClaimStatusValue` | 列挙。応答の本文の状態。値の名前と順序は `ClaimStatus` と同じ。 |
| 承認者の役割 | `ApproverRoleValue` | 列挙。応答の本文の承認ルートと次の承認者。値の名前と順序は `ApproverRole` と同じ。 |
| — | `UpperSnakeCaseEnumConverter<T>` | 列挙の値と、申請 API の表記（`PENDING_APPROVAL` の形）を相互に変換する `JsonConverter<T>`。実装のために設けた。対応する用語はない。CS-057 |
| — | `ApiExceptionHandler` | 例外を Problem Details に変換する。`IExceptionHandler` を実装する。実装のために設けた。対応する用語はない。CS-060 |
| — | `InvalidRequestHandler` | 入力の形式の誤りを、400 の Problem Details に変換する（`Handle`）。`static` のクラスとする。実装のために設けた。対応する用語はない。CS-060 |

## 層に属さない共通のプロジェクト

層に属さない共通のプロジェクト（`Fullness.Expense.Shared`）のうち、変換のインターフェイスを `Adapter` に配置します。`InternalException` は「例外」に記述します。

| ユビキタス言語 | C# | 備考 |
|---|---|---|
| — | `IAdapter` | 変換元 `S` を変換先 `T` に変換するインターフェイス（`Convert`）。各層の Adapter が実装する。実装のために設けた。対応する用語はない。CS-005、CS-011 |
| — | `IBidirectionalAdapter` | `IAdapter` を継承し、変換先 `T` から変換元 `S` を復元する（`Restore`）インターフェイス。実装のために設けた。対応する用語はない。CS-005、CS-011 |

## 設定

設定用のクラスは、`Fullness.Expense.Host.Config` に配置します。いずれも、依存性の注入への登録を行う `static` のクラスとします。

| ユビキタス言語 | C# | 備考 |
|---|---|---|
| — | `DomainFactoryConfiguration` | `[DomainFactory]` が付いたクラスを登録する（`AddDomainFactories`）。実装のために設けた。対応する用語はない。CS-023 |
| — | `DomainServiceConfiguration` | `[DomainService]` が付いたクラスを登録する（`AddDomainServices`）。実装のために設けた。対応する用語はない。CS-023 |
| — | `ApplicationConfiguration` | アプリケーション層の Adapter、インタラクター、共通の部品を登録する（`AddApplication`）。実装のために設けた。対応する用語はない。CS-050 |
| — | `ClockConfiguration` | 時計（`TimeProvider`）を登録する（`AddClock`）。実装のために設けた。対応する用語はない。CS-046 |
| — | `InfrastructureConfiguration` | データベースの接続、`ExpenseDbContext`、Adapter、リポジトリの実装、`EfTransactionManager`、`SampleEmployeeLoader` を登録する（`AddInfrastructure`）。実装のために設けた。対応する用語はない。CS-037 |
| — | `PresentationConfiguration` | プレゼンテーション層の Adapter、コントローラ、失敗の応答、OpenAPI の仕様を登録する（`AddPresentation`）。実装のために設けた。対応する用語はない。CS-060 |

## ステップ定義

テストの構成は、`../design/testing.md` に従います。

| ユビキタス言語 | C# | 備考 |
|---|---|---|
| — | `<対象のクラス>TestSteps` | ステップ定義（`ExpenseClaimTestSteps` など）。実装のために設けた。対応する用語はない。 |
| — | `CommonSteps` | 単体テストの共通ステップ（`Fullness.Expense.Steps.Unit`）。実装のために設けた。対応する用語はない。 |
| — | `UnitScenarioContext` | 単体テストのステップ定義のクラスの間で共有する、シナリオごとの状態（`Fullness.Expense.Steps.Unit`）。実装のために設けた。対応する用語はない。CS-028 |
| — | `SubmissionPolicyStub`、`ApprovalRoutePolicyStub` | `SubmissionPolicy` と `ApprovalRoutePolicy` のテストダブル。前提で与えた結果を返す。`ExpenseClaimTestSteps` の中の `private` なクラスとする。実装のために設けた。対応する用語はない。CS-024 |
| — | `ParameterTypes` | ステップ文のパラメータ型（`Fullness.Expense.Steps.Common`）。実装のために設けた。対応する用語はない。 |
| — | `StepValueConverter` | ステップ文と表の値を、ドメインの値に変換する（`Fullness.Expense.Steps.Common`）。`static` のメソッドだけを持つ。項目と値を並べた表は、`ToItems` で、項目の名前と値の対応に変換する。実装のために設けた。対応する用語はない。 |
| — | `RepositoryTestConfiguration` | リポジトリの実装の結合テストで、依存性の注入とメモリ上の SQLite を、シナリオごとに構築する（`Fullness.Expense.Infrastructure.Repository`）。リポジトリの処理を、呼び出すごとに別のスコープで実行する（`Execute`）。実装のために設けた。対応する用語はない。CS-040 |
| — | `InteractorCommonSteps` | インタラクターの結合テストの共通ステップ（`Fullness.Expense.Application.Interactor`）。実装のために設けた。対応する用語はない。 |
| — | `InteractorScenarioContext` | インタラクターの結合テストのステップ定義のクラスの間で共有する、シナリオごとの状態（`Fullness.Expense.Application.Interactor`）。実装のために設けた。対応する用語はない。 |
| — | `InteractorTestConfiguration` | インタラクターの結合テストで、依存性の注入とメモリ上の SQLite を、シナリオごとに構築する（`Fullness.Expense.Application.Interactor`）。処理を、呼び出すごとに別のスコープで実行する（`Execute`）。実装のために設けた。対応する用語はない。CS-052 |
| — | `TestClock` | シナリオの中で日付を設定できる時計（`Fullness.Expense.Steps.Common`）。日付は `SetToday` で設定し、`Today` で取得する。実装のために設けた。対応する用語はない。CS-046 |
| — | `ApprovalRouteEqualityTest` | MSTest のテスト（`Fullness.Expense.Domain.Model`）。検証の内容は `testing.md`「6. MSTest のテスト」に従う。実装のために設けた。対応する用語はない。CS-031 |
| — | `EfExpenseClaimRepositoryExceptionTest`、`EfEmployeeRepositoryExceptionTest` | MSTest のテスト（`Fullness.Expense.Infrastructure.Repository`）。データベースへのアクセスの例外の変換を検証する。検証の内容は `testing.md`「6. MSTest のテスト」に従う。実装のために設けた。対応する用語はない。CS-039 |
| — | `EfTransactionManagerRollbackTest` | MSTest のテスト（`Fullness.Expense.Infrastructure.Transaction`）。例外が発生した場合の取り消しを検証する。実装のために設けた。対応する用語はない。CS-045 |
| — | `OperatorRoleFinderExceptionTest` | MSTest のテスト（`Fullness.Expense.Application.Interactor`）。申請者が登録されていない経費申請を、システムの内部のエラーとすることを検証する。実装のために設けた。対応する用語はない。CS-051 |
| — | `ControllerTestConfiguration` | コントローラの結合テストで、アプリケーションの全体を、シナリオごとに起動する（`Fullness.Expense.Presentation.Controller`）。要求は `Client` で送信する。前提の処理は、呼び出すごとに別のスコープで実行する（`Execute`）。実装のために設けた。対応する用語はない。CS-061 |
| — | `ApiExceptionHandlerInternalErrorTest` | MSTest のテスト（`Fullness.Expense.Presentation.Handler`）。500 の応答と、ログの出力を検証する。実装のために設けた。対応する用語はない。CS-062 |
| — | `ExpenseClaimControllerOpenApiTest` | MSTest のテスト（`Fullness.Expense.Presentation.Controller`）。生成された OpenAPI の仕様と、Swagger UI を検証する。実装のために設けた。対応する用語はない。CS-062 |
| — | `ClaimContentRequestFormatTest` | MSTest のテスト（`Fullness.Expense.Presentation.Request`）。シナリオで扱わない、要求の本文の形式を検証する。実装のために設けた。対応する用語はない。CS-062 |
| — | `ValueEnumConsistencyTest` | MSTest のテスト（`Fullness.Expense.Presentation.Value`）。プレゼンテーション層とドメイン層の列挙の値の一致を検証する。実装のために設けた。対応する用語はない。CS-062 |
| — | `LayerDependencyTest` | MSTest のテスト（`Fullness.Expense`、`Fullness.Expense.Architecture.Tests`）。層の依存を検証する。実装のために設けた。対応する用語はない。CS-063 |

ステップ文とメソッド名の対応は、次のとおりです。同じステップ文には、定義するクラスが異なっても、同じメソッド名を使用します。

| 種別 | ステップ文 | メソッド名 | 定義するクラス |
|---|---|---|---|
| ならば | 申請は受け付けられる | `SubmissionIsAccepted` | `CommonSteps`、`SubmitExpenseClaimInteractorTestSteps` |
| ならば | 申請は{受け付けない理由}ため受け付けられない | `SubmissionIsRejectedBecause` | `CommonSteps`、`SubmitExpenseClaimInteractorTestSteps` |
| ならば | 承認ルートは {承認ルート} になる | `ApprovalRouteIs` | `CommonSteps` |
| 前提 | 承認ルートが {承認ルート} の経費申請がある | `ClaimWithApprovalRouteExists` | `ExpenseClaimTestSteps` |
| 前提 | 状態が {状態} の経費申請がある | `ClaimWithStatusExists` | `ExpenseClaimTestSteps` |
| 前提 | 承認の記録は {承認の記録} である | `ApprovedRolesAre` | `ExpenseClaimTestSteps` |
| 前提 | 経費申請の状態は {状態} である | `ClaimStatusIs` | `ExpenseClaimTestSteps` |
| 前提 | 経費申請の内容は {金額} の {種別} である | `ClaimContentIs` | `ExpenseClaimTestSteps` |
| 前提 | 経費申請の内容は、次のとおりである: | `ClaimContentIsAsFollows` | `ExpenseClaimTestSteps` |
| 前提 | 承認ルートの決定の結果は {承認ルート} である | `DecidedApprovalRouteIs` | `ExpenseClaimTestSteps` |
| 前提 | 申請の検証は{受け付けない理由}ため受け付けない | `SubmissionPolicyRejectsBecause` | `ExpenseClaimTestSteps` |
| 前提 | 申請者が {金額} の {種別} で再申請した | `ApplicantResubmitted` | `ExpenseClaimTestSteps` |
| 前提 | {役割}が経費申請を差し戻した | `ApproverSentBack` | `ExpenseClaimTestSteps`、`InteractorCommonSteps`、`ExpenseClaimControllerTestSteps` |
| もし | 申請者が {金額} の {種別} を申請する | `ApplicantSubmits` | `ExpenseClaimTestSteps`、`SubmitExpenseClaimInteractorTestSteps` |
| もし | {役割}が経費申請を承認する | `ApproverApproves` | `ExpenseClaimTestSteps`、`ApproveExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | {役割}が経費申請を差し戻す | `ApproverSendsBack` | `ExpenseClaimTestSteps`、`SendBackExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | 申請者が {金額} の {種別} で再申請する | `ApplicantResubmits` | `ExpenseClaimTestSteps`、`ResubmitExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | 申請者でない社員が {金額} の {種別} で再申請する | `NonApplicantResubmits` | `ExpenseClaimTestSteps`、`ResubmitExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | 申請者が経費申請を取り下げる | `ApplicantWithdraws` | `ExpenseClaimTestSteps`、`WithdrawExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | 申請者でない社員が経費申請を取り下げる | `NonApplicantWithdraws` | `ExpenseClaimTestSteps`、`WithdrawExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | {役割}が経費申請を精算する | `ApproverSettles` | `ExpenseClaimTestSteps`、`SettleExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| ならば | 経費申請は{役割}の承認待ちになる | `ClaimIsPendingApprovalBy` | `ExpenseClaimTestSteps` |
| ならば | 経費申請は{役割}の承認待ちのままである | `ClaimRemainsPendingApprovalBy` | `ExpenseClaimTestSteps` |
| ならば | 経費申請は{状態}になる | `ClaimBecomes` | `ExpenseClaimTestSteps` |
| ならば | 経費申請は{状態}のままである | `ClaimRemains` | `ExpenseClaimTestSteps` |
| ならば | 承認の記録は {承認の記録} になる | `ApprovedRolesBecome` | `ExpenseClaimTestSteps` |
| ならば | 承認の記録は {承認の記録} のままである | `ApprovedRolesRemain` | `ExpenseClaimTestSteps` |
| ならば | 経費申請の内容は {金額} の {種別} になる | `ClaimContentBecomes` | `ExpenseClaimTestSteps` |
| ならば | 経費申請の内容は {金額} の {種別} のままである | `ClaimContentRemains` | `ExpenseClaimTestSteps` |
| ならば | 経費申請の内容は、次のとおりになる: | `ClaimContentBecomesAsFollows` | `ExpenseClaimTestSteps` |
| ならば | 承認は受け付けられない | `ApprovalIsNotAllowed` | `ExpenseClaimTestSteps`、`ApproveExpenseClaimInteractorTestSteps` |
| ならば | 差戻しは受け付けられない | `SendBackIsNotAllowed` | `ExpenseClaimTestSteps`、`SendBackExpenseClaimInteractorTestSteps` |
| ならば | 再申請は受け付けられない | `ResubmissionIsNotAllowed` | `ExpenseClaimTestSteps`、`ResubmitExpenseClaimInteractorTestSteps` |
| ならば | 取り下げは受け付けられない | `WithdrawalIsNotAllowed` | `ExpenseClaimTestSteps`、`WithdrawExpenseClaimInteractorTestSteps` |
| ならば | 精算は受け付けられない | `SettlementIsNotAllowed` | `ExpenseClaimTestSteps`、`SettleExpenseClaimInteractorTestSteps` |
| ならば | 再申請は{受け付けない理由}ため受け付けられない | `ResubmissionIsRejectedBecause` | `ExpenseClaimTestSteps`、`ResubmitExpenseClaimInteractorTestSteps` |
| 前提 | 承認ルートは {承認ルート} である | `ApprovalRouteIsGiven` | `ApprovalRouteTestSteps` |
| もし | 承認の記録が {承認の記録} のときの、次の承認者を求める | `FindsNextApprover` | `ApprovalRouteTestSteps` |
| ならば | 次の承認者は{役割}になる | `NextApproverIs` | `ApprovalRouteTestSteps` |
| ならば | 次の承認者はいない | `NoNextApprover` | `ApprovalRouteTestSteps` |
| もし | 受け付けない理由 {受け付けない理由} の文面を求める | `FindsMessage` | `RejectionReasonTestSteps` |
| ならば | 文面は {文面} になる | `MessageIs` | `RejectionReasonTestSteps` |
| もし | {金額} の {種別} の承認ルートを決定する | `DecidesApprovalRoute` | `ApprovalRoutePolicyTestSteps` |
| 前提 | 申請日は {日付} である | `SubmissionDateIs` | `SubmissionPolicyTestSteps` |
| もし | 発生日 {日付}、金額 {金額}、領収書 {領収書} の申請を検証する | `ValidatesSubmission` | `SubmissionPolicyTestSteps` |
| 前提 | 申請者には、上長と部門長がいる | `ApplicantHasSupervisorAndDepartmentHead` | `ApproverRoleResolverTestSteps` |
| 前提 | 申請者は経理部門の担当者である | `ApplicantIsAccountingStaff` | `ApproverRoleResolverTestSteps` |
| 前提 | 操作する社員は申請者の上長である | `OperatorIsSupervisorOfApplicant` | `ApproverRoleResolverTestSteps` |
| 前提 | 操作する社員は申請者の部門長である | `OperatorIsDepartmentHeadOfApplicant` | `ApproverRoleResolverTestSteps` |
| 前提 | 操作する社員は経理部門の担当者である | `OperatorIsAccountingStaff` | `ApproverRoleResolverTestSteps` |
| 前提 | 操作する社員は申請者本人である | `OperatorIsApplicant` | `ApproverRoleResolverTestSteps` |
| 前提 | 操作する社員は、申請者の上長、部門長、経理部門の担当者のいずれでもない | `OperatorIsOtherEmployee` | `ApproverRoleResolverTestSteps` |
| もし | 役割を判定する | `ResolvesRole` | `ApproverRoleResolverTestSteps` |
| ならば | 役割は{役割}になる | `RoleIs` | `ApproverRoleResolverTestSteps` |
| ならば | 役割なしになる | `RoleIsNone` | `ApproverRoleResolverTestSteps` |
| 前提 | 次の経費申請を保存した | `ClaimWasSaved` | `EfExpenseClaimRepositoryTestSteps` |
| もし | 次の経費申請を保存する | `SavesClaim` | `EfExpenseClaimRepositoryTestSteps` |
| もし | 保存した経費申請を、次の内容に変更して保存する | `SavesChangedClaim` | `EfExpenseClaimRepositoryTestSteps` |
| もし | 保存した経費申請の識別子で、経費申請を取得する | `FindsSavedClaim` | `EfExpenseClaimRepositoryTestSteps` |
| もし | 最初に保存した経費申請の識別子で、経費申請を取得する | `FindsFirstSavedClaim` | `EfExpenseClaimRepositoryTestSteps` |
| もし | 保存していない識別子で、経費申請を取得する | `FindsUnsavedClaim` | `EfExpenseClaimRepositoryTestSteps` |
| ならば | 取得した経費申請は、保存した経費申請と同じ内容である | `RetrievedClaimIsSameAsSaved` | `EfExpenseClaimRepositoryTestSteps` |
| ならば | 取得した経費申請は、変更後の経費申請と同じ内容である | `RetrievedClaimIsSameAsChanged` | `EfExpenseClaimRepositoryTestSteps` |
| ならば | 取得した経費申請は、最初に保存した経費申請と同じ内容である | `RetrievedClaimIsSameAsFirstSaved` | `EfExpenseClaimRepositoryTestSteps` |
| ならば | 経費申請は取得できない | `ClaimIsNotFound` | `EfExpenseClaimRepositoryTestSteps` |
| 前提 | 次の社員を保存した | `EmployeeWasSaved` | `EfEmployeeRepositoryTestSteps` |
| もし | 次の社員を保存する | `SavesEmployee` | `EfEmployeeRepositoryTestSteps` |
| もし | 保存した社員を、次の内容に変更して保存する | `SavesChangedEmployee` | `EfEmployeeRepositoryTestSteps` |
| もし | 保存した社員の識別子で、社員を取得する | `FindsSavedEmployee` | `EfEmployeeRepositoryTestSteps` |
| もし | 最初に保存した社員の識別子で、社員を取得する | `FindsFirstSavedEmployee` | `EfEmployeeRepositoryTestSteps` |
| もし | 保存していない識別子で、社員を取得する | `FindsUnsavedEmployee` | `EfEmployeeRepositoryTestSteps` |
| ならば | 取得した社員は、保存した社員と同じ内容である | `RetrievedEmployeeIsSameAsSaved` | `EfEmployeeRepositoryTestSteps` |
| ならば | 取得した社員は、変更後の社員と同じ内容である | `RetrievedEmployeeIsSameAsChanged` | `EfEmployeeRepositoryTestSteps` |
| ならば | 取得した社員は、最初に保存した社員と同じ内容である | `RetrievedEmployeeIsSameAsFirstSaved` | `EfEmployeeRepositoryTestSteps` |
| ならば | 社員は取得できない | `EmployeeIsNotFound` | `EfEmployeeRepositoryTestSteps` |
| 前提 | 今日は {日付} である | `TodayIs` | `InteractorCommonSteps`、`ExpenseClaimControllerTestSteps` |
| 前提 | 申請者と、申請者の上長、部門長、経理部門の担当者が登録されている | `EmployeesAreRegistered` | `InteractorCommonSteps`、`ExpenseClaimControllerTestSteps` |
| 前提 | 申請者が {金額} の {種別} を申請した | `ApplicantSubmitted` | `InteractorCommonSteps`、`ExpenseClaimControllerTestSteps` |
| 前提 | 申請者が {日付} に、発生日 {日付} で申請した | `ApplicantSubmittedOn` | `InteractorCommonSteps` |
| 前提 | 申請者が次の内容で申請した: | `ApplicantSubmittedWithContent` | `InteractorCommonSteps`、`ExpenseClaimControllerTestSteps` |
| 前提 | {役割}が経費申請を承認した | `ApproverApproved` | `InteractorCommonSteps`、`ExpenseClaimControllerTestSteps` |
| ならば | その操作は受け付けられない | `OperationIsNotAllowed` | `InteractorCommonSteps` |
| ならば | 登録されている経費申請は{役割}の承認待ちである | `RegisteredClaimIsPendingApprovalBy` | `InteractorCommonSteps` |
| ならば | 登録されている経費申請は承認済みである | `RegisteredClaimIsApproved` | `InteractorCommonSteps` |
| ならば | 登録されている経費申請は差戻しである | `RegisteredClaimIsReturned` | `InteractorCommonSteps` |
| ならば | 登録されている経費申請は取下げ済みである | `RegisteredClaimIsWithdrawn` | `InteractorCommonSteps` |
| ならば | 登録されている経費申請は精算済みである | `RegisteredClaimIsSettled` | `InteractorCommonSteps` |
| ならば | 登録されている経費申請の承認の記録に、{役割}の承認が加わる | `ApprovalIsRecordedFor` | `InteractorCommonSteps` |
| ならば | 登録されている経費申請は変わらない | `RegisteredClaimIsUnchanged` | `InteractorCommonSteps` |
| ならば | 経費申請が存在しないことが通知される | `ClaimNotFoundIsNotified` | `InteractorCommonSteps` |
| ならば | 登録されている経費申請の承認ルートは {承認ルート} である | `RegisteredClaimApprovalRouteIs` | `InteractorCommonSteps` |
| もし | 申請者が 発生日 {日付}、金額 {金額}、領収書 {領収書} で申請する | `ApplicantSubmitsWithDetails` | `SubmitExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | 登録されていない社員が {金額} の {種別} を申請する | `UnregisteredEmployeeSubmits` | `SubmitExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| ならば | 登録されている経費申請の申請者と内容は、申請したとおりである | `RegisteredClaimMatchesSubmission` | `SubmitExpenseClaimInteractorTestSteps` |
| ならば | 経費申請は登録されない | `ClaimIsNotRegistered` | `SubmitExpenseClaimInteractorTestSteps` |
| もし | 申請者が経費申請を承認する | `ApplicantApproves` | `ApproveExpenseClaimInteractorTestSteps` |
| もし | 登録されていない社員が経費申請を承認する | `UnregisteredEmployeeApproves` | `ApproveExpenseClaimInteractorTestSteps` |
| もし | 上長が登録されていない経費申請を承認する | `ApprovesUnregisteredClaim` | `ApproveExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| ならば | 承認は受け付けられる | `ApprovalIsAccepted` | `ApproveExpenseClaimInteractorTestSteps` |
| もし | 申請者が経費申請を差し戻す | `ApplicantSendsBack` | `SendBackExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | 登録されていない社員が経費申請を差し戻す | `UnregisteredEmployeeSendsBack` | `SendBackExpenseClaimInteractorTestSteps` |
| もし | 上長が登録されていない経費申請を差し戻す | `SendsBackUnregisteredClaim` | `SendBackExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| ならば | 差戻しは受け付けられる | `SendBackIsAccepted` | `SendBackExpenseClaimInteractorTestSteps` |
| もし | 申請者が 発生日 {日付}、金額 {金額}、領収書 {領収書} で再申請する | `ApplicantResubmitsWithDetails` | `ResubmitExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | 申請者が次の内容で再申請する: | `ApplicantResubmitsWithContent` | `ExpenseClaimTestSteps`、`ResubmitExpenseClaimInteractorTestSteps` |
| もし | 登録されていない社員が {金額} の {種別} で再申請する | `UnregisteredEmployeeResubmits` | `ResubmitExpenseClaimInteractorTestSteps` |
| もし | 申請者が登録されていない経費申請を再申請する | `ResubmitsUnregisteredClaim` | `ResubmitExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| ならば | 再申請は受け付けられる | `ResubmissionIsAccepted` | `ResubmitExpenseClaimInteractorTestSteps` |
| ならば | 登録されている経費申請の内容は、再申請したとおりである | `RegisteredClaimMatchesResubmission` | `ResubmitExpenseClaimInteractorTestSteps` |
| ならば | 登録されている経費申請の承認の記録はない | `RegisteredClaimHasNoApprovals` | `ResubmitExpenseClaimInteractorTestSteps` |
| もし | 経費申請を参照する | `FindsClaim` | `FindExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | 登録されていない経費申請を参照する | `FindsUnregisteredClaim` | `FindExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| ならば | 参照した経費申請は、次の内容である: | `FoundClaimIs` | `FindExpenseClaimInteractorTestSteps` |
| ならば | 参照した経費申請の識別子は、申請した経費申請の識別子である | `FoundClaimIdIsSubmittedId` | `FindExpenseClaimInteractorTestSteps` |
| もし | 登録されていない社員が経費申請を取り下げる | `UnregisteredEmployeeWithdraws` | `WithdrawExpenseClaimInteractorTestSteps` |
| もし | 申請者が登録されていない経費申請を取り下げる | `WithdrawsUnregisteredClaim` | `WithdrawExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| ならば | 取り下げは受け付けられる | `WithdrawalIsAccepted` | `WithdrawExpenseClaimInteractorTestSteps` |
| もし | 申請者が経費申請を精算する | `ApplicantSettles` | `SettleExpenseClaimInteractorTestSteps` |
| もし | 登録されていない社員が経費申請を精算する | `UnregisteredEmployeeSettles` | `SettleExpenseClaimInteractorTestSteps` |
| もし | 経理が登録されていない経費申請を精算する | `SettlesUnregisteredClaim` | `SettleExpenseClaimInteractorTestSteps`、`ExpenseClaimControllerTestSteps` |
| ならば | 精算は受け付けられる | `SettlementIsAccepted` | `SettleExpenseClaimInteractorTestSteps` |
| もし | 申請者が次の内容で申請する: | `ApplicantSubmitsWithContent` | `ExpenseClaimTestSteps`、`ExpenseClaimControllerTestSteps` |
| もし | 申請者が {入力項目} を入力せずに申請する | `ApplicantSubmitsWithout` | `ExpenseClaimControllerTestSteps` |
| もし | 申請者が 摘要 を空にして申請する | `ApplicantSubmitsWithEmptyDescription` | `ExpenseClaimControllerTestSteps` |
| もし | 申請者が 種別 に {word} を指定して申請する | `ApplicantSubmitsWithUndefinedType` | `ExpenseClaimControllerTestSteps` |
| もし | 申請者が 金額 {金額}、摘要 を空にして申請する | `ApplicantSubmitsWithAmountAndEmptyDescription` | `ExpenseClaimControllerTestSteps` |
| もし | 操作する社員を指定せずに {金額} の {種別} を申請する | `SubmitsWithoutEmployee` | `ExpenseClaimControllerTestSteps` |
| もし | 申請者が {入力項目} を入力せずに再申請する | `ApplicantResubmitsWithout` | `ExpenseClaimControllerTestSteps` |
| もし | 形式の誤った識別子で経費申請を参照する | `FindsClaimWithMalformedId` | `ExpenseClaimControllerTestSteps` |
| ならば | 応答の状態コードは {int} である | `ResponseStatusIs` | `ExpenseClaimControllerTestSteps` |
| ならば | 応答の Location は、応答の本文の経費申請を指す | `LocationPointsToClaim` | `ExpenseClaimControllerTestSteps` |
| ならば | 応答の本文は、次の内容である: | `ResponseBodyIs` | `ExpenseClaimControllerTestSteps` |
| ならば | 応答の本文の id は、前提で申請した経費申請の識別子である | `ResponseIdIsSubmittedClaimId` | `ExpenseClaimControllerTestSteps` |
| ならば | 応答の本文は、状態コード {int} の Problem Details である | `ResponseIsProblemDetails` | `ExpenseClaimControllerTestSteps` |
| ならば | 応答の本文に {word} の項目はない | `ResponseBodyHasNo` | `ExpenseClaimControllerTestSteps` |

### パラメータ型

パラメータ型は、`ParameterTypes` に配置します。変換は `StepValueConverter` が行い、2つのクラスで同じメソッド名を使用します。メソッド名は `To` で始めます（CS-029）。{文面} は「」の中を取り出すだけであり、{入力項目} は文字列をそのまま渡すだけであるため、`StepValueConverter` には変換のメソッドを設けません。

| パラメータ型 | 受け付ける文字列 | 変換後の型 | メソッド名 |
|---|---|---|---|
| {日付} | 「2027年9月15日」の形。月と日は1桁または2桁。 | `DateOnly` | `ToDate` |
| {金額} | 「10,000円」の形。カンマは省略できる。マイナスの符号を許す。 | `Money` | `ToMoney` |
| {種別} | 交通費、会議費、備品、交際費 | `ExpenseType` | `ToExpenseType` |
| {役割} | 上長、部門長、経理 | `ApproverRole` | `ToApproverRole` |
| {承認ルート} | 役割（上長、部門長、経理）を承認の順序に並べ、読点「、」で区切ったもの。例：「上長、部門長、経理」 | `ApprovalRoute` | `ToApprovalRoute` |
| {承認の記録} | 「なし」、または役割を承認の順序に並べ、読点「、」で区切ったもの。例：「上長、部門長」 | `IReadOnlyList<ApproverRole>` | `ToApprovedRoles` |
| {状態} | 承認待ち、差戻し、承認済み、精算済み、取下げ済み | `ClaimStatus` | `ToClaimStatus` |
| {領収書} | あり、なし | `bool` | `ToReceiptAttached` |
| {受け付けない理由} | 金額が下限に満たない、発生日が未来の日付である、申請期限を過ぎている、領収書が添付されていない | `RejectionReason` | `ToRejectionReason` |
| {文面} | 「」で囲んだ文字列。例：「金額は1円以上で入力してください。」 | `string`（「」の中だけ） | `ToMessage` |
| {入力項目} | 種別、金額、発生日、摘要、領収書の有無 | `string` | `ToInputItem` |
