# アーキテクチャ

層構成と依存の向き、プロジェクトと名前空間の構成を記述します。設計の判断は開発者が行い、AI はこの文書に従います。判断の理由は `decisions.md` に記録します。

層の構成と責務の分担は、Java 版と同じです（CS-008）。

## 1. 層構成

層構成と依存の向きを、次のアーキテクチャ図に示します（CS-065）。

![アーキテクチャ図](images/architecture.png)

- 図は、クラス名ではなく、役割の名前で、役割の関係を示しています。このプロジェクトの経費申請の集約は、ほかのエンティティを保持せず、申請者を社員の識別子で参照します。
- 起動と設定（Host）は、記載していません。すべての層への線が必要になり、図が込み入るためです。Host の役割は、「起動と設定（Host）」に記述します。
- Factory を使用する側の矢印は、線が重なるため、省いています。Factory は、インフラストラクチャ層の Adapter が、経費申請の復元に使用します。
- DbContext から Entity への線は、線が重なるため、省いています。DbContext（`ExpenseDbContext`）は、Entity を表に対応づけます（CS-035）。
- 参照する処理のインタラクター（`FindExpenseClaimInteractor`）は、ITransactionManager を使用しません（CS-044）。

| 層 | 責務 | 依存してよい層 | 設計の文書 |
|---|---|---|---|
| ドメイン層 | 業務の判断。値オブジェクト、エンティティ、ドメインサービス。 | なし | `domain.md` |
| アプリケーション層 | ユースケースの実行。ドメイン層の呼び出しの順序を制御する。操作する社員の役割の判定を呼び出し、トランザクションを管理する。 | ドメイン層 | `application.md` |
| インフラストラクチャ層 | 永続化、外部との接続。 | ドメイン層、アプリケーション層 | `infrastructure.md` |
| プレゼンテーション層 | API の入出力。HTTP の要求と応答の変換、失敗の応答への変換。 | アプリケーション層、ドメイン層（例外だけ） | `presentation.md` |

依存の向きは、内側（ドメイン層）に向けます。ドメイン層は、ASP.NET Core と Entity Framework Core に依存させません。ドメイン層で使用できるのは、.NET の標準ライブラリだけです。

プレゼンテーション層とアプリケーション層は、ユースケースの入力（Command）と出力（Result）でやり取りします。プレゼンテーション層は、ドメイン層のうち例外（`Domain.Exceptions`）だけを参照します。経費申請の処理を直接呼び出すことはせず、処理はアプリケーション層を通して呼び出します。

アプリケーション層は、ユースケースのインターフェイス（`Application.UseCase`）と、その実装であるインタラクター（`Application.Interactor`）に分けます。プレゼンテーション層は、アプリケーション層のうち `Application.UseCase`、`Application.Command`、`Application.Result`、`Application.Exceptions` を参照し、`Application.Interactor`、`Application.Adapter`、`Application.Transaction` を参照しません。1つのユースケースに、1つのインターフェイスと1つのインタラクターを対応させます。

### 層に属さない共通のプロジェクト（Shared）

Shared は層ではなく、どの層にも属さない共通のプロジェクトです。ドメインモデルが使用せず、複数の層で使用するクラスを置きます。Shared は、.NET の標準ライブラリと Shared 自身だけに依存します。ドメイン層は、Shared を参照しません。

システムの内部のエラーを表す例外（`InternalException`）は、`Shared.Exceptions` に置きます（CS-038）。

層をまたぐモデルの変換は、各層の Adapter が担当します。変換のインターフェイスは `Shared.Adapter` に置き、各層の Adapter は、これを実装して、その層の `Adapter` の名前空間に置きます（CS-005、CS-011）。

| インターフェイス | 処理 |
|---|---|
| `IAdapter<S, T>` | 変換元 `S` を変換先 `T` に変換する（`Convert`） |
| `IBidirectionalAdapter<S, T>` | `IAdapter<S, T>` を継承し、変換先 `T` から変換元 `S` を復元する（`Restore`） |

### 起動と設定（Host）

アプリケーションの起動と、依存性の注入の設定は、`Fullness.Expense.Host` に置きます（CS-009）。Java 版の起動クラスと `config` に対応します。ドメイン層の `[DomainService]` と `[DomainFactory]` が付いたクラスは、属性をもとに `Host.Config` が登録します（CS-023）。データベースの選択と、インフラストラクチャ層のクラスの登録も、`Host.Config` が行います（CS-035、CS-037）。アプリケーション層のクラスと時計の登録も、同じです（CS-046、CS-050）。プレゼンテーション層のクラス、失敗の応答、OpenAPI の仕様の登録も、同じです（CS-060）。Host は、すべての層を参照できる唯一のプロジェクトです。Host を参照する `src/` のプロジェクトは設けません。

### 集約の組み立て（Factory）

Factory の実装（`ExpenseClaimFactory`）は、Domain のプロジェクトの中に置きます。経費申請（`ExpenseClaim`）のコンストラクタは `internal` とします（CS-006）。

## 2. プロジェクトの構成

層ごとにプロジェクトを分けます（CS-004）。

| プロジェクト | 内容 | 参照するプロジェクト |
|---|---|---|
| `Fullness.Expense.Domain` | ドメイン層 | なし |
| `Fullness.Expense.Application` | アプリケーション層 | Domain、Shared |
| `Fullness.Expense.Infrastructure` | インフラストラクチャ層 | Domain、Application、Shared |
| `Fullness.Expense.Presentation` | プレゼンテーション層 | Application、Domain、Shared |
| `Fullness.Expense.Shared` | 層に属さない共通のプロジェクト | なし |
| `Fullness.Expense.Host` | 起動と設定 | Domain、Application、Infrastructure、Presentation、Shared |

共通の設定は `Directory.Build.props` に、ライブラリの版は `Directory.Packages.props` に記述します（CS-019）。

### 層の依存の検証

プロジェクトの参照に含まれない層を使用すると、ビルドが失敗します。プロジェクトの参照だけでは防げない規則は、ArchUnitNET を使用したテスト `LayerDependencyTest` で検証します（CS-063）。

| 規則 | 検証の方法 |
|---|---|
| ドメイン層は、ASP.NET Core と Entity Framework Core に依存しない | `LayerDependencyTest` |
| ドメイン層は、他の層（アプリケーション層、インフラストラクチャ層、プレゼンテーション層、設定）に依存しない | プロジェクトの参照 |
| ドメイン層は、.NET の標準ライブラリと、ドメイン層自身だけに依存する | プロジェクトの参照（Shared と他の層）、`LayerDependencyTest`（外部のライブラリ） |
| アプリケーション層は、インフラストラクチャ層とプレゼンテーション層に依存しない | プロジェクトの参照 |
| プレゼンテーション層は、インフラストラクチャ層に依存しない | プロジェクトの参照、`LayerDependencyTest` |
| プレゼンテーション層は、アプリケーション層のインタラクターに依存しない | `LayerDependencyTest` |
| プレゼンテーション層は、`Domain.Model`、`Domain.Service`、`Domain.Repository`、`Domain.Factory` に依存しない | `LayerDependencyTest` |
| プレゼンテーション層は、アプリケーション層の Adapter（`Application.Adapter`）に依存しない | `LayerDependencyTest` |
| プレゼンテーション層は、トランザクションの管理のインターフェイス（`Application.Transaction`）に依存しない | `LayerDependencyTest` |
| プレゼンテーション層以外のクラスは、OpenAPI の属性に依存しない | `LayerDependencyTest` |
| Shared は、.NET の標準ライブラリと Shared 自身だけに依存する | プロジェクトの参照（層）、`LayerDependencyTest`（外部のライブラリ） |
| Shared の Adapter のインターフェイスを実装するクラスは、各層の `Adapter` の名前空間に置く | `LayerDependencyTest` |
| `ExpenseClaim` のコンストラクタを呼び出すのは、`ExpenseClaim` と `ExpenseClaimFactory` だけである | `LayerDependencyTest` |

`internal` のコンストラクタは、Domain のプロジェクトのすべてのクラスから呼び出せます。そのため、最後の規則は `LayerDependencyTest` で検証します。

「プレゼンテーション層は、インフラストラクチャ層に依存しない」は、プロジェクトの参照を1つ加えると破ることができるため、`LayerDependencyTest` にも置きます。「プロジェクトの参照」だけで検証する2つの規則は、破る参照を加えると参照が循環し、ビルドが失敗するため、`LayerDependencyTest` には置きません。

層の規則を変更した場合は、プロジェクトの参照と `LayerDependencyTest` も、同じ作業の中で更新します。

## 3. 名前空間の構成

Java 版のパッケージ `jp.co.fullness.expense` に、名前空間 `Fullness.Expense` を対応させます（CS-010）。その下の名前は、Java 版と同じ単数形とします。ただし、例外の名前空間は、.NET の型 `System.Exception` と重なるため、`Exceptions` とします（CS-020）。各層の名前空間は、クラスの種類ごとに分けます。フォルダは名前空間に揃え、クラスを作成する段階で作成します。

```
Fullness.Expense
├── Domain                    ドメイン層（段階2）
│   ├── Model                 エンティティ、値オブジェクト、Factory の実装と組み立ての元になる値
│   ├── Service               ドメインサービスと、[DomainService]
│   ├── Factory               Factory のインターフェイスと、[DomainFactory]
│   ├── Repository            リポジトリのインターフェイス
│   └── Exceptions            業務上の失敗を表す例外
├── Application               アプリケーション層（段階4）
│   ├── UseCase               ユースケースのインターフェイス
│   ├── Command               ユースケースの入力（Command）
│   ├── Result                ユースケースの出力（Result）
│   ├── Adapter               Command からドメイン層の値への変換と、経費申請から Result への変換を担当する Adapter
│   ├── Interactor            ユースケースの実装と、インタラクターの共通の部品
│   ├── Transaction           トランザクションの管理のインターフェイス
│   └── Exceptions            ユースケースの結果を表す例外
├── Infrastructure            インフラストラクチャ層（段階3）
│   ├── Adapter               ドメイン層のクラスと Entity Framework Core 用のクラスを相互に変換する Adapter
│   ├── Entity                Entity Framework Core 用のクラス
│   ├── Repository            ExpenseDbContext と、リポジトリの実装
│   ├── Transaction           トランザクションの管理の実装
│   └── Initializer           起動の際の初期化（サンプルの社員の登録）
├── Presentation              プレゼンテーション層（段階5）
│   ├── Controller            申請 API の要求を受け取るクラスと、OpenAPI の説明
│   ├── Request               要求の本文
│   ├── Response              応答の本文
│   ├── Adapter               要求の本文から Command への変換と、Result から応答の本文への変換を担当する Adapter
│   ├── Value                 要求と応答の本文で使用する列挙と、その表記を変換するクラス
│   └── Handler               例外と入力の形式の誤りを、失敗の応答に変換するクラス
├── Host                      起動と設定
│   └── Config                依存性の注入の設定
└── Shared                    層に属さない共通のプロジェクト
    ├── Adapter               変換のインターフェイス
    └── Exceptions            システムの内部のエラーを表す例外
```

## 4. テストのプロジェクトの構成

テストのプロジェクトは、層ごとに分けます（CS-017）。テストの設計の詳細は、`testing.md` に記述します。

| プロジェクト | 内容 | 水準 | 参照する .feature |
|---|---|---|---|
| `Fullness.Expense.Domain.Tests` | ドメイン層のテスト | 単体テスト | `features/domain/` |
| `Fullness.Expense.Infrastructure.Tests` | インフラストラクチャ層のテスト | 結合テスト | `features/infrastructure/` |
| `Fullness.Expense.Application.Tests` | アプリケーション層のテスト | 結合テスト | `features/application/` |
| `Fullness.Expense.Presentation.Tests` | プレゼンテーション層のテスト | 結合テスト | `features/presentation/` |
| `Fullness.Expense.Architecture.Tests` | 層の依存の検証（`LayerDependencyTest`） | — | なし |
| `Fullness.Expense.Tests.Common` | 単体テストと結合テストで共通に使用する、パラメータ型と値の変換 | — | なし |

テストのクラスの名前空間は、テストの対象のクラスに揃えます（例：`Fullness.Expense.Domain.Tests` のクラスは `Fullness.Expense.Domain.Model` などに置く）。`Fullness.Expense.Tests.Common` の名前空間は、Java 版の `steps.common` に揃え、`Fullness.Expense.Steps.Common` とします。`Fullness.Expense.Domain.Tests` のうち、単体テストの共通ステップと、共有する状態の名前空間は、Java 版の `steps.unit` に揃え、`Fullness.Expense.Steps.Unit` とします。

### .feature の参照

.feature は、リポジトリの直下の `features/` に置き、テストのプロジェクトから `ReqnrollFeatureFiles` で参照します（CS-018）。Reqnroll は、.feature からテストのクラスを生成します。生成されたコードは `obj/` に出力され、`features/` には出力されません。

各テストのプロジェクトの `reqnroll.json` には、`Fullness.Expense.Tests.Common` を指定します。この指定により、共通のパラメータ型を読み込みます。
