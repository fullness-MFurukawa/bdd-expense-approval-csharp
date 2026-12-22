# bdd-expense-approval

経費精算の承認業務を題材に、Gherkin で記述した仕様（`.feature`）を実行するサンプルの C# 版です。Java 版と同じ `.feature` を、1行も変更せずに使用します。

Java 版のリポジトリ：https://github.com/fullness-MFurukawa/bdd-expense-approval-java

現在は、段階4（アプリケーション層）までを実装しています。プレゼンテーション層のプロジェクトは空です。段階の一覧は、`docs/work/tasks.md` に示します。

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
| `docs/design/testing.md` | テストの設計（テストの構成、層ごとのテストの水準、ステップ定義の構成） |
| `docs/design/decisions.md` | 設計判断の記録 |
| `docs/design/images/` | クラス図の画像 |
| `docs/shared/ubiquitous-language.md` | ユビキタス言語（業務担当者と開発者が共有する用語と、その意味） |
| `docs/shared/glossary.md` | 対訳表（ユビキタス言語の用語と、クラス名、メソッド名などの対応） |
| `docs/work/tasks.md` | 実装タスク |
| `features/` | .feature（層ごとのフォルダに配置する） |
| `src/` | 実装のプロジェクト（層ごとのプロジェクト、`Shared`、`Host`） |
| `tests/` | テストのプロジェクト（C# + Reqnroll + MSTest） |
| `CLAUDE.md` | 規約ファイル |
| `bdd-expense-approval.slnx` | ソリューション |
| `Directory.Build.props` | すべてのプロジェクトに共通の設定 |
| `Directory.Packages.props` | 使用するライブラリの版 |

プレゼンテーション層の設計の文書は、段階5で作成します。対訳表とテストの設計の文書には、段階5で追記します。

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

ドメイン層のテスト101件（シナリオ96件と、MSTest のテスト5件）、アプリケーション層のテスト52件（シナリオ51件と、MSTest のテスト1件）、インフラストラクチャ層のテスト22件（シナリオ15件と、MSTest のテスト7件）が成功します。プレゼンテーション層のシナリオ32件は、ステップ定義がないため、スキップされます。

シナリオの一覧は、次のコマンドで確認できます。

```bash
dotnet test --list-tests
```

1つの層だけを実行する場合は、テストのプロジェクトを指定します。

```bash
dotnet test tests/Fullness.Expense.Domain.Tests
```
