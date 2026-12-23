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
| `docs/design/images/` | クラス図の画像 |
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
