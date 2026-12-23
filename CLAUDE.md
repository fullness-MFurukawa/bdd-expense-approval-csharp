# プロジェクトの指示

書籍『実践 振る舞い駆動開発』のサンプルプロジェクトの C# 版です。経費精算の承認業務を題材に、Gherkin で記述した仕様（`.feature`）を C# で実行します。

この文書は、段階6（GitHub Actions のワークフロー）までを反映した版です。段階が進むごとに、必要な方針を追加します。

## 守るべき事項

### 日本語で対話する

質問、報告、文書は、すべて日本語で記述してください。

### 表記を統一する

interface の日本語の表記は「インターフェイス」とします。文書、XML ドキュメントコメント、コメントに適用します。

### 推測で補わない

`docs/requirements/regulation.md` と `docs/requirements/requirements.md` に記述されていない値や文言を、推測で補わないでください。判断が必要な箇所に達した場合は、作業を進める前に質問してください。

対象となるのは、金額や日数などの数値、エラーメッセージの文面、境界値の扱い、条件が競合した場合の優先順位、規程に記載のない手続きです。いずれも業務上の判断であり、開発側で定めてよいものではありません。

### 仕様を変更しない

`features/` の配下の .feature は、Java 版と同じ内容に保ちます。1行も変更しないでください。`docs/requirements/` の文書は、指示がない限り変更しないでください。シナリオが失敗する場合は、実装を修正してください。仕様の変更が必要と判断した場合は、変更する前に質問してください。

### Java 版を変更しない

Java 版のリポジトリ（`../../Java/bdd-expense-approval`）は、参照するために読み取るだけとし、変更しないでください。

### 指示していない機能や文書を加えない

機能や文書の追加が必要と判断した場合は、追加する前に質問してください。

### コミットしない

コミットは、開発者が行います。

### 文書の役割

| 文書 | 役割 |
|---|---|
| `docs/requirements/regulation.md` | 経費精算規程。業務担当者が作成した原文。変更しない。 |
| `docs/requirements/requirements.md` | 要件定義。ユースケース記述（流れと分岐の構造）と、受け入れ基準（具体的な値で定めた規則）で記述する。 |
| `features/<層>/<種類>/*.feature` | 実行可能な仕様。テストの対象のクラスごとに1つあり、層ごとのフォルダ（`features/domain/model/ExpenseClaim.feature` など）に配置する。 |
| `docs/shared/ubiquitous-language.md` | ユビキタス言語。業務担当者と開発者が共有する用語と、その意味を定める。実装言語に依存しない。 |
| `docs/shared/glossary.md` | 対訳表。ユビキタス言語の用語と、クラス名、属性名、メソッド名、列挙の値の対応を定める。 |
| `docs/design/architecture.md` | アーキテクチャ。層構成、依存の向き、プロジェクトと名前空間の構成を定める。 |
| `docs/design/domain.md` | ドメイン層の設計。ドメインモデル、状態遷移、業務上の失敗の表現を定める。 |
| `docs/design/testing.md` | テストの設計。テストの構成、層ごとのテストの水準、シナリオの書式、ステップ定義の構成を定める。 |
| `docs/design/infrastructure.md` | インフラストラクチャ層の設計。永続化を定める。 |
| `docs/design/application.md` | アプリケーション層の設計。ユースケースの実行の手順を定める。 |
| `docs/design/presentation.md` | プレゼンテーション層の設計。申請 API の入出力と、失敗の応答を定める。 |
| `docs/design/decisions.md` | 設計判断の記録。判断と、その理由を記録する。 |
| `docs/work/tasks.md` | 実装タスク。作業はこの文書のタスクを単位として進める。 |

### .feature の記述

.feature は、次の規則で記述されています。開発者の指示で変更または追加する場合も、この規則に従ってください。

- 先頭に `# language: ja` を宣言し、日本語キーワード（機能、背景、シナリオ、シナリオアウトライン、例、前提、もし、ならば、かつ）で記述する。
- 1つのシナリオで1つの振る舞いを扱う。
- 観測できる振る舞いだけを記述する。画面の操作手順や内部の処理は記述しない。ただし、ドメイン層の単体テストのシナリオでは、協調するクラスをテストダブルに替えるため、協調するクラスの結果を前提として記述できる。
- 具体的な値を使用する。
- 先頭のコメントに、テストの対象のクラス、検証の方針、規則の出典を記述する。業務処理のメソッドごとに、メソッドとの対応を示す区切りのコメントを置く。
- 機能に `@unit`（単体テスト）または `@integration`（結合テスト）のタグを付ける。インタラクターとコントローラのシナリオには、対応するフローの番号のタグ（`@REQ-1-A1` など）を付ける。
- シナリオの名前は、条件と結果を読点で区切った形（「〜の場合、〜になる」「〜すると、〜になる」「〜の〜は、受け付けない」）とする。

コメントに含まれる Java 版の用語（H2、JPA、JUnit、MockMvc など）は、`README.md`「.feature の用語の読み替え」に従って読み替える。

## 設計の方針

設計の判断は開発者が行います。設計の文書に記述されていない判断が必要になった場合や、設計の変更が必要と判断した場合は、作業を進める前に質問してください。

C# 版の設計判断に記録のない事項は、Java 版の設計判断に従います（`docs/design/decisions.md`）。

### 層構成

- 層構成、依存の向き、プロジェクトと名前空間の構成は、`docs/design/architecture.md` に従う。
- ドメイン層（`Fullness.Expense.Domain`）は、ASP.NET Core と Entity Framework Core に依存させない。ドメイン層で使用できるのは、.NET の標準ライブラリだけである。
- ドメインモデルは、`docs/design/domain.md` に従う。
- ユースケースの実行の手順は、`docs/design/application.md` に従う。
- 申請 API の入出力と、失敗の応答は、`docs/design/presentation.md` に従う。入出力は Java 版と同じにする。Java 版との差が生じた場合は、同じ文書の「6. Java 版との差」に記録する（CS-053）。
- 永続化は、`docs/design/infrastructure.md` に従う。表と列への対応づけは、`ExpenseDbContext` に記述する。SQLite に依存する処理は、`Fullness.Expense.Host` だけに置く（CS-035）。
- プロジェクトの参照は、`docs/design/architecture.md`「2. プロジェクトの構成」の表に従う。表にない参照を加えない。
- アプリケーションの起動と、依存性の注入の設定は、`Fullness.Expense.Host` に置く。
- ドメインサービスには `[DomainService]` を、Factory の実装には `[DomainFactory]` を付ける。依存性の注入への登録は、`Host.Config` が行う（CS-023）。
- リポジトリの処理は、同期の処理とする（CS-026）。
- Factory の実装は `Fullness.Expense.Domain` の中に置き、集約のコンストラクタは `internal` とする。経費申請の復元は、Factory を通す方法だけとする。
- アプリケーション層は、ユースケースのインターフェイス（`Application.UseCase`）と、その実装であるインタラクター（`Application.Interactor`）に分ける。ユースケースのインターフェイスは、Command を受け取り、Result を返す。Command と Result の項目は標準の型とし、ドメイン層の型を使用しない。
- 1つのユースケースに、1つのインターフェイスと1つのインタラクターを対応させる。インターフェイスの処理は `Execute` の1つだけとする。複数のインタラクターで共通の処理は、`Application.Interactor` の中の共通の部品とする。共通の部品は `public` とするが、使用するのはインタラクターだけとする（CS-047）。
- 経費申請を変更するインタラクターは、取得から保存までの処理を、`ITransactionManager` の `Execute` で囲む。参照する処理では、トランザクションを使用しない（CS-043、CS-044）。使用漏れはテストで検出されないため、インタラクターを追加または変更した場合は、コードで確かめる（CS-045）。
- 今日の日付は、`TimeProvider` の `GetLocalNow` から取得する。`DateTime.Now` などのサーバーの時計を使用しない（CS-046）。
- プレゼンテーション層は、アプリケーション層のうち `Application.UseCase`、`Application.Command`、`Application.Result`、`Application.Exceptions` を参照し、`Application.Interactor`、`Application.Adapter`、`Application.Transaction` を参照しない。ドメイン層のうち例外（`Domain.Exceptions`）だけを参照し、要求と応答の本文の種別、状態、役割には、プレゼンテーション層の列挙（`Presentation.Value`）を使用する。
- 各層の名前空間は、クラスの種類ごとに分ける（`docs/design/architecture.md`「3. 名前空間の構成」）。
- 列挙の値と申請 API の表記の変換には、`UpperSnakeCaseEnumConverter<T>` を使用する。標準の `JsonStringEnumConverter` は、小文字などの表記も受け付けるため、使用しない（CS-057）。
- 要求の本文の入力の形式は、`ClaimContentRequest` の属性で検証する。コントローラに検証の処理を記述しない（CS-058）。
- 例外の失敗の応答への変換は、`ApiExceptionHandler` だけで行う。システムの内部のエラーのログの出力も、ここだけで行う（CS-060）。
- OpenAPI の属性は、プレゼンテーション層だけで使用する。操作の説明は、`ExpenseClaimController.OpenApi.cs` に記述する（CS-055）。
- `Fullness.Expense.Shared` は、層ではなく、どの層にも属さない共通のプロジェクトである。.NET の標準ライブラリと Shared 自身だけに依存させる。ドメイン層は、Shared を参照しない。システムの内部のエラーは `Shared.Exceptions` に、変換のインターフェイス（`IAdapter`、`IBidirectionalAdapter`）は `Shared.Adapter` に置く。各層の Adapter は、その層の `Adapter` の名前空間に置く。
- 層の依存は、プロジェクトの参照と、`LayerDependencyTest`（ArchUnitNET）で検証する。層の規則を変更した場合は、同じ作業の中で両方を更新する。「〜だけに依存する」規則には、違反を見逃すため、`OnlyDependOn` を使用しない（CS-063）。
- ライブラリの版は、`Directory.Packages.props` に記述する。ライブラリは、使用する段階で加える。

### 単一責任の原則

- 1つのクラスは、1つの責務だけを持つ。
- 既存のクラスに、責務の異なる処理を加えない。責務の異なる処理が必要な場合は、クラスを分ける。
- 次の責務は、担当するクラスを定めている。
  - モデルの変換は、各層の Adapter が担当する。
  - 値からの集約の組み立て（復元）は、Factory が担当する。新しい経費申請の作成は、業務の操作であるため、`ExpenseClaim` の申請する処理が担当する。
  - 値の保持は、Entity Framework Core 用のクラス、Command、Result、要求と応答の本文が担当する。これらのクラスには、変換の処理を持たせない。

### 命名

- クラス名、属性名、メソッド名、列挙の値は、対訳表（`docs/shared/glossary.md`）に従う。
- 対訳表に無い名前が必要になった場合は、名前を付ける前に質問する。
- インターフェイスの名前には `I` を付ける。メソッドの名前は、大文字で始める（CS-011）。
- 列挙の値の名前は `PendingApproval` の形とする。申請 API の `PENDING_APPROVAL` の形への変換は、プレゼンテーション層が行う（CS-013、CS-022）。
- リポジトリの実装の名前は `Ef` で始める（CS-012）。

### 業務上の失敗

- 業務上の失敗は、`ClaimRejectedException` と `OperationNotAllowedException` の2種類の例外で表す。使い分けは、`docs/design/domain.md` の「3. 業務上の失敗と例外」に従う。
- 通知する文面は、`docs/requirements/requirements.md` の受け入れ基準に記述された文面と、一字一句一致させる。文面を追加または変更しない。

### システムの内部のエラー

- リポジトリの実装は、データベースへのアクセスの例外（`DbUpdateException`、`DbException`）を、原因の例外を保持した `InternalException` に変換する。それ以外の例外は変換しない（CS-038）。

### テストの構成

- テストの構成は、`docs/design/testing.md` に従う。
- テストのプロジェクトは、層ごとに分ける（`docs/design/architecture.md`「4. テストのプロジェクトの構成」）。
- テストの対象のクラス、.feature、ステップ定義を1対1に対応させる。ステップ定義は `<対象のクラス>TestSteps` とする。テストのクラスは Reqnroll が .feature から生成するため、テストドライバは作成しない。
- リポジトリの実装の2つのクラスは、クラスと .feature の名前を一致させる規則の例外とする（CS-012）。
- ドメイン層は単体テストとし、協調するクラスは、継承して処理を上書きしたテストダブルに替える（CS-024）。リポジトリの実装、インタラクター、コントローラは結合テストとする。
- リポジトリの実装の結合テストでは、保存と取得を、`RepositoryTestConfiguration` の `Execute` で、それぞれ別のスコープで実行する（CS-040）。インタラクターの結合テストでは、操作の前の取得、ユースケースの実行、操作の後の取得を、`InteractorTestConfiguration` で、それぞれ別のスコープで実行する（CS-052）。コントローラの結合テストでは、`ControllerTestConfiguration` でアプリケーションの全体を起動し、要求を `Client` で送信する（CS-061）。
- 承認ルートの等価性（CS-031）、例外の変換、変更の取り消し（CS-045）、データの不整合（CS-051）、500 の応答、OpenAPI の仕様、要求の本文の形式（CS-062）、層の依存、プレゼンテーション層とドメイン層の列挙の値の一致は、MSTest のテストで検証する。
- ステップ定義を作成した際は、対象の処理に誤りを入れて、対応するシナリオが失敗することを確かめる。誤りは、リポジトリではなく、一時的なコピーに1つずつ入れる。検出されなかった誤りがある場合は、報告し、対応を開発者に確認する（`docs/design/testing.md`「7. ステップ定義を作成した際の確認」）。

### ステップ定義

- ステップ定義の名前空間は、テストの対象のクラスに揃える。メソッド名は、対訳表の「ステップ定義」に従う。
- 単体テストの共通ステップは `Fullness.Expense.Steps.Unit` の `CommonSteps` に、ステップ定義のクラスの間で共有する状態は `UnitScenarioContext` に置く。インタラクターの結合テストでは、`Fullness.Expense.Application.Interactor` の `InteractorCommonSteps` と `InteractorScenarioContext` に置く。コントローラの結合テストには、共通ステップを設けない（CS-061）。
- 同じプロジェクトの中で、同じステップ文のステップ定義を重複させない。重複すると、Reqnroll の実行が失敗する（CS-017）。
- パラメータ型と、ステップ文と表の値の変換は、`Fullness.Expense.Tests.Common` の `ParameterTypes` と `StepValueConverter` に置く。
- ステップ定義には、業務の規則を記述しない。テストの対象の呼び出しと、結果の検証だけを行う。
- シナリオに記述のない項目（発生日、摘要、領収書の有無）には、申請が受け付けられる値を与える。

### 文書の更新

- 実装の中で、設計または名前の追加や変更が生じた場合は、同じ作業の中で、対訳表と設計の文書を更新する。
- ユビキタス言語（`docs/shared/ubiquitous-language.md`）は、Java 版と同じ内容に保つ。用語の追加または変更が必要になった場合は、変更する前に質問する。
- 設計判断を追加した場合は、`docs/design/decisions.md` に、`CS-` で始まる番号で記録する。Java 版の設計判断は、「Java 版 D-094」の形で参照する。

## ディレクトリ構成

```
docs/
├── requirements/         要件定義に分類される文書
│   ├── regulation.md     経費精算規程
│   ├── requirements.md   要件定義（ユースケース記述、受け入れ基準）
│   └── images/           ユースケース図の画像
├── design/               設計に分類される文書
│   ├── architecture.md   アーキテクチャ
│   ├── domain.md         ドメイン層の設計
│   ├── application.md    アプリケーション層の設計
│   ├── infrastructure.md インフラストラクチャ層の設計
│   ├── presentation.md   プレゼンテーション層の設計
│   ├── testing.md        テストの設計
│   ├── decisions.md      設計判断の記録
│   └── images/           アーキテクチャ図、クラス図などの画像
├── shared/               要件定義と設計の両方で使用する文書
│   ├── ubiquitous-language.md  ユビキタス言語
│   └── glossary.md       対訳表
└── work/                 作業の進め方と記録に関する文書
    └── tasks.md          実装タスク
features/                 .feature（Java 版と同じ内容）
├── domain/               ドメイン層の単体テスト
├── application/          インタラクターの結合テスト
├── infrastructure/       リポジトリの実装の結合テスト
└── presentation/         コントローラの結合テスト
src/                      実装のプロジェクト
tests/                    テストのプロジェクト
.github/workflows/        GitHub Actions のワークフロー
```
