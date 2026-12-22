# インフラストラクチャ層の設計

永続化を記述します。クラス名は、対訳表（`../shared/glossary.md`）に従います。設計の判断は開発者が行い、AI はこの文書に従います。判断の理由は `decisions.md` に記録します。

## 1. 構成

インフラストラクチャ層のクラスは、`Fullness.Expense.Infrastructure` の配下に、クラスの種類ごとに分けて配置します。

| 名前空間 | クラス | 責務 |
|---|---|---|
| `Infrastructure.Adapter` | `ExpenseClaimEntityAdapter` | 経費申請と `ExpenseClaimEntity` を相互に変換する |
| | `EmployeeEntityAdapter` | 社員と `EmployeeEntity` を相互に変換する |
| `Infrastructure.Entity` | `ExpenseClaimEntity` | 経費申請を保存する Entity Framework Core 用のクラス。値の保持だけを担当する |
| | `ApproverRoleEntity` | 承認ルートと承認の記録の1件（順序と、承認者の役割）を保存する Entity Framework Core 用のクラス。値の保持だけを担当する |
| | `EmployeeEntity` | 社員を保存する Entity Framework Core 用のクラス。値の保持だけを担当する |
| `Infrastructure.Repository` | `ExpenseDbContext` | Entity Framework Core 用のクラスと、表の対応づけを定める（CS-035） |
| | `EfExpenseClaimRepository` | ドメイン層の `IExpenseClaimRepository` の実装 |
| | `EfEmployeeRepository` | ドメイン層の `IEmployeeRepository` の実装 |
| `Infrastructure.Transaction` | `EfTransactionManager` | アプリケーション層の `ITransactionManager` の実装。`ExpenseDbContext` のトランザクションの中で、処理を実行する（CS-043） |
| `Infrastructure.Initializer` | `SampleEmployeeLoader` | 起動の際に、サンプルの社員を登録する |

Entity Framework Core 用のクラスは、値の保持だけを担当します。変換の処理は持たず、Adapter が使用するために、すべての項目を受け取る `public` のコンストラクタと、値を取得するプロパティを持ちます。値を変更する処理は公開しません。表と列への対応づけは、属性ではなく `ExpenseDbContext` に記述します。

インフラストラクチャ層が使用するライブラリは、`Microsoft.EntityFrameworkCore.Relational` とします。SQLite の選択は `Fullness.Expense.Host` が行うため、`Microsoft.EntityFrameworkCore.Sqlite` は Host だけに加えます（CS-035）。

### 依存性の注入

依存性の注入への登録は、`Host.Config` が行います。テストも、同じ登録を使用します（CS-040）。

| 設定のクラス | 登録するもの | 有効期間 |
|---|---|---|
| `DomainFactoryConfiguration`（`AddDomainFactories`） | `[DomainFactory]` の付いた Factory の実装。`IFactory<S, T>` の型で登録する（CS-023） | シングルトン |
| `InfrastructureConfiguration`（`AddInfrastructure`） | データベースを保持するための接続、2つの Adapter | シングルトン |
| | `ExpenseDbContext`、2つのリポジトリの実装、`EfTransactionManager`、`SampleEmployeeLoader` | スコープ |

リポジトリの実装は、ドメイン層のインターフェイスの型で登録します。`EfTransactionManager` は、アプリケーション層の `ITransactionManager` の型で登録します。

## 2. Entity Framework Core 用のクラスと、ドメイン層のクラスの分離

Entity Framework Core 用のクラスは、ドメイン層のクラスとは別に作成します。ドメイン層は、Entity Framework Core に依存させません。

ドメイン層のクラスと Entity Framework Core 用のクラスの相互の変換は、Adapter（`IBidirectionalAdapter` の実装）が行います。リポジトリの実装は、Adapter を使用して変換します。

- 保存する（`Convert`）：経費申請の属性を、Entity Framework Core 用のクラスに写す。
- 取得する（`Restore`）：Entity Framework Core 用のクラスの内容から `ExpenseClaimSnapshot` を作成し、Factory の `Create` で経費申請を組み立てる。検証と承認ルートの決定は行わない。Adapter は、Factory をインターフェイスの型（`IFactory<ExpenseClaimSnapshot, ExpenseClaim>`）で受け取る。

| 経費申請の属性 | 保存の形 |
|---|---|
| 経費申請の識別子 | `Guid` の主キー |
| 申請者 | 社員の識別子の文字列 |
| 種別、状態 | 列挙の値の名前（`PendingApproval` の形の文字列） |
| 金額 | 整数 |
| 発生日 | 日付 |
| 承認ルート、承認の記録 | 承認者の役割の名前と順序を、1件ずつ別の表に保存する（`OwnsMany`。CS-034） |

データベースから取得した承認ルートと承認の記録の並びの順序は、保証されません。Entity Framework Core が生成する SQL は、すべての集まりの順序を指定するわけではないためです。`Restore` は、保存した順序（`OrderIndex`）で並べてから、経費申請を組み立てます。

### 保存する処理

保存する処理（`Save`）は、次の順に実行します（CS-036）。

1. 識別子で、保存済みの内容を取得する。
2. 保存済みの内容がある場合は、取り除く対象にする（`Remove`）。
3. 変換した内容を加える（`Add`）。
4. 直ちにデータベースに反映する（`SaveChanges`）。

直ちに反映するのは、制約違反などを、トランザクションのコミットまで持ち越さず、リポジトリの処理の中で検出して変換するためです。

### データベースへのアクセスのエラー

リポジトリの実装は、データベースへのアクセスの例外を捕まえ、原因の例外を保持した `InternalException`（`Shared.Exceptions`）に変換します（CS-038）。上位の層は、Entity Framework Core やデータベースの例外の型に依存しません。

| 処理 | 変換する例外 |
|---|---|
| 保存する（`Save`） | `DbUpdateException`（データベースへの反映の失敗）、`DbException`（保存済みの内容の取得の失敗） |
| 取得する（`FindById`） | `DbException` |

- トランザクションの開始とコミットの際のエラーは、リポジトリの処理の外で発生するため、変換しません。
- データベースの値を列挙の値に変換できない場合などの `InvalidOperationException` は、プログラムの誤りと区別できないため、変換しません。
- 変換しない例外は、プレゼンテーション層が、扱っていない例外として 500 の応答にします（`presentation.md`「システムの内部のエラー（500）」）。

### トランザクションとの関係

トランザクションの範囲は、インタラクターが定めます（`application.md`「トランザクション」）。`EfTransactionManager` は、`ExpenseDbContext` でトランザクションを開始し、処理が正常に終わればコミットします。例外の場合は、コミットせずに終了し、変更を取り消します（CS-043）。インフラストラクチャ層は、次の事項を前提とします。

- 1つのユースケースの中の2つのリポジトリの実装は、同じスコープの `ExpenseDbContext` を共有する。開始したトランザクションの中で `SaveChanges` を実行しても、コミットしない限り、すべての変更を取り消せる。
- トランザクションは、開始の時点で書き込みの権利を得る。ほかのトランザクションが終了するまで、開始を待つため、取得から保存までの処理は、並行して実行されない。
- `TransactionScope` は使用できない。Entity Framework Core の SQLite が対応していない。
- 保存に失敗した後は、同じスコープで処理を続けない。`ExpenseDbContext` に失敗した変更が残り、次の保存で再び反映されようとするためである。

## 3. データベース

SQLite をメモリ上で使用します。表は、起動の際に `ExpenseDbContext` の対応づけから作成します（`EnsureCreated`）。

| 表 | 内容 | Entity Framework Core 用のクラス |
|---|---|---|
| `expense_claim` | 経費申請 | `ExpenseClaimEntity` |
| `expense_claim_approval_route` | 承認ルート（承認者の役割と、順序） | `ApproverRoleEntity` |
| `expense_claim_approved_role` | 承認の記録（承認者の役割と、順序） | `ApproverRoleEntity` |
| `employee` | 社員 | `EmployeeEntity` |

表の名前は、Java 版と同じです（CS-034）。

### 接続を保つ方法

メモリ上のデータベースは、すべての接続を閉じると消えます。名前を付けた共有のデータベース（`Mode=Memory`、`Cache=Shared`）を使用し、データベースを保持するための接続を1つ、アプリケーションの終了まで開いたままにします。`ExpenseDbContext` は、それぞれ別の接続を開きます（CS-037）。

データベースの名前は、依存性の注入の設定を構築するごとに変えます。テストでは、シナリオごとに別のデータベースを使用します。

コミットしていない変更がある表を、別の接続から読み取ると、コミットされるまで待ちます。待つ時間が制限を超えると失敗するため、トランザクションは短く保ちます。

## 4. サンプルの社員

起動の際に、`Program.cs` が、表を作成した後に `SampleEmployeeLoader` の `Load` を呼び出し、次の社員を登録します（CS-041）。社員は名前を持ちません。

| 社員の識別子 | 上長 | 部門長 | 経理部門の担当者 |
|---|---|---|---|
| `E001`（申請者） | `E002` | `E003` | いいえ |
| `E002`（上長） | なし | なし | いいえ |
| `E003`（部門長） | なし | なし | いいえ |
| `E004`（経理） | なし | なし | はい |

リポジトリの実装の結合テストでは、`Program.cs` を実行しないため、登録されません。
