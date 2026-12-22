# bdd-expense-approval

経費精算の承認業務を題材に、Gherkin で記述した仕様（`.feature`）を実行するサンプルの C# 版です。Java 版と同じ `.feature` を、1行も変更せずに使用します。

Java 版のリポジトリ：https://github.com/fullness-MFurukawa/bdd-expense-approval-java

現在は、段階1（リポジトリの土台）です。プロジェクトは空であり、経費精算の処理は実装していません。段階の一覧は、`docs/work/tasks.md` に示します。

## 構成

| ディレクトリ・ファイル | 内容 |
|---|---|
| `docs/requirements/regulation.md` | 経費精算規程（業務担当者が作成した原文） |
| `docs/requirements/requirements.md` | 要件定義（ユースケース記述と受け入れ基準） |
| `docs/requirements/images/` | ユースケース図の画像 |
| `docs/design/architecture.md` | アーキテクチャ（層構成、依存の向き、プロジェクトの構成） |
| `docs/design/decisions.md` | 設計判断の記録 |
| `docs/shared/ubiquitous-language.md` | ユビキタス言語（業務担当者と開発者が共有する用語と、その意味） |
| `docs/work/tasks.md` | 実装タスク |
| `features/` | .feature（層ごとのフォルダに配置する） |
| `src/` | 実装のプロジェクト（層ごとのプロジェクト、`Shared`、`Host`） |
| `tests/` | テストのプロジェクト（C# + Reqnroll + MSTest） |
| `CLAUDE.md` | 規約ファイル |
| `bdd-expense-approval.slnx` | ソリューション |
| `Directory.Build.props` | すべてのプロジェクトに共通の設定 |
| `Directory.Packages.props` | 使用するライブラリの版 |

層ごとの設計の文書、対訳表（`docs/shared/glossary.md`）、テストの設計の文書は、対応する段階で作成します。`ubiquitous-language.md` にある対訳表への参照は、段階2で有効になります。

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

段階1ではステップ定義がないため、190件のシナリオはすべてスキップされます。

シナリオの一覧は、次のコマンドで確認できます。

```bash
dotnet test --list-tests
```

1つの層だけを実行する場合は、テストのプロジェクトを指定します。

```bash
dotnet test tests/Fullness.Expense.Domain.Tests
```
