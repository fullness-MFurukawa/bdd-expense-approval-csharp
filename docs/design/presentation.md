# プレゼンテーション層の設計

申請 API の入出力を記述します。クラス名は、対訳表（`../shared/glossary.md`）に従います。設計の判断は開発者が行い、AI はこの文書に従います。判断の理由は `decisions.md` に記録します。

申請 API の入出力（パス、要求と応答の本文の項目の名前、値の表記、状態コード、失敗の応答の形式）は、Java 版と同じです。Java 版と異なる点は、「6. Java 版との差」に記述します。

## 1. 構成

プレゼンテーション層のクラスは、`Fullness.Expense.Presentation` の配下に、クラスの種類ごとに分けて配置します。

| 名前空間 | クラス | 責務 |
|---|---|---|
| `Presentation.Controller` | `ExpenseClaimController` | 申請 API の要求を受け取り、Command を作成してユースケースを呼び出す |
| | `ExpenseClaimApiFilter` | OpenAPI の属性で記述できない説明（`Location` ヘッダー、操作する社員の識別子の例、要求の本文の例）を、仕様に加える（CS-055） |
| `Presentation.Request` | `ClaimContentRequest` | 申請と再申請の要求の本文。入力の形式の制約を属性で示す。値の保持だけを担当する |
| `Presentation.Response` | `ExpenseClaimResponse` | 応答の本文。値の保持だけを担当する |
| `Presentation.Adapter` | `ClaimContentRequestAdapter` | 要求の本文（`ClaimContentRequest`）を、Command の経費申請の内容（`ClaimContent`）に変換する |
| | `ExpenseClaimResponseAdapter` | ユースケースの結果（`ExpenseClaimResult`）を、応答の本文（`ExpenseClaimResponse`）に変換する |
| `Presentation.Value` | `ExpenseTypeValue`、`ClaimStatusValue`、`ApproverRoleValue` | 要求と応答の本文で使用する種別、状態、役割の列挙。値の名前と順序は、ドメイン層の列挙と一致させる |
| | `UpperSnakeCaseEnumConverter<T>` | 列挙の値と、申請 API の表記（`PENDING_APPROVAL` の形）を、JSON の読み書きの際に相互に変換する（CS-057） |
| `Presentation.Handler` | `ApiExceptionHandler` | 例外を Problem Details（RFC 9457）に変換する（CS-060） |
| | `InvalidRequestHandler` | 入力の形式の誤りを、400 の Problem Details に変換する（CS-060） |

プレゼンテーション層が参照できる範囲は、`architecture.md`「1. 層構成」に従います。アプリケーション層のうち `Application.UseCase`、`Application.Command`、`Application.Result`、`Application.Exceptions` を、ドメイン層のうち `Domain.Exceptions` だけを参照します。

### コントローラ

`ExpenseClaimController` は、7つのユースケースのインターフェイス（`ISubmitExpenseClaimUseCase` など）と、2つの Adapter を、コンストラクタで受け取ります。

要求の本文を `ClaimContentRequestAdapter` で `ClaimContent` に変換し、ヘッダーとパスの値と合わせて Command を作成します。ユースケースの結果は、`ExpenseClaimResponseAdapter` で応答の本文に変換します。

コントローラは `partial` のクラスとし、2つのファイルに分けます（CS-055）。

| ファイル | 内容 |
|---|---|
| `ExpenseClaimController.cs` | 要求の対応づけ（パス、ヘッダー、本文）と処理 |
| `ExpenseClaimController.OpenApi.cs` | 7つの操作の説明と応答（OpenAPI の属性）。Java 版の `ExpenseClaimApi` に対応する |

### 列挙

プレゼンテーション層の列挙の値の名前は、ドメイン層と同じ `PendingApproval` の形とします（CS-013）。Adapter は、値の名前で、文字列と列挙を変換します。申請 API の表記への変換は、`UpperSnakeCaseEnumConverter<T>` を `[JsonConverter]` で列挙に付けて行います（CS-057）。

プレゼンテーション層とドメイン層の列挙の値の名前と順序が一致することは、MSTest のテスト `ValueEnumConsistencyTest` で検証します。

### 依存性の注入と起動

依存性の注入への登録は、`Host.Config` の `PresentationConfiguration`（`AddPresentation`）が行います。

| 登録するもの | 内容 |
|---|---|
| 2つの Adapter | シングルトン。状態を持たない |
| コントローラ | JSON の項目の名前の大文字と小文字を区別する（CS-058）。入力の形式の誤りの応答は、`InvalidRequestHandler` が作成する |
| Problem Details | ASP.NET Core が作成する Problem Details から、`type` と `traceId` を除く（CS-060） |
| `ApiExceptionHandler` | `AddExceptionHandler` で登録する |
| OpenAPI の仕様 | 「5. OpenAPI」に従う |

`Program.cs` は、次の順序で要求の処理を設定します。

1. 例外の変換（`UseExceptionHandler`）
2. 本文のない失敗の応答（パスの不一致など）の、Problem Details への変換（`UseStatusCodePages`）
3. OpenAPI の仕様と Swagger UI
4. コントローラ（`MapControllers`）

## 2. API

| ユースケース | メソッドとパス | 要求の本文 | 成功の応答 |
|---|---|---|---|
| REQ-1 申請する | `POST /api/expense-claims` | 経費申請の内容 | 201。`Location` ヘッダーに `/api/expense-claims/{id}` を含める |
| REQ-2 承認する | `POST /api/expense-claims/{id}/approval` | なし | 200 |
| REQ-3 差し戻す | `POST /api/expense-claims/{id}/send-back` | なし | 200 |
| REQ-4 修正して再申請する | `POST /api/expense-claims/{id}/resubmission` | 経費申請の内容 | 200 |
| REQ-5 参照する | `GET /api/expense-claims/{id}` | なし | 200 |
| REQ-6 取り下げる | `POST /api/expense-claims/{id}/withdrawal` | なし | 200 |
| REQ-7 精算する | `POST /api/expense-claims/{id}/settlement` | なし | 200 |

成功した場合は、いずれも経費申請を応答の本文として返します。

### 操作する社員

認証は範囲に含めません。操作する社員の識別子は、要求のヘッダー `X-Employee-Id` で指定します。

## 3. 本文の形式

### 経費申請の内容（要求）

```json
{
  "type": "TRANSPORTATION",
  "amount": 10000,
  "incurredOn": "2027-09-15",
  "description": "業務のための経費",
  "receiptAttached": true
}
```

### 経費申請（応答）

```json
{
  "id": "1b4e28ba-2fa1-11d2-883f-0016d3cca427",
  "applicantId": "E001",
  "type": "TRANSPORTATION",
  "amount": 10000,
  "incurredOn": "2027-09-15",
  "description": "業務のための経費",
  "receiptAttached": true,
  "status": "PENDING_APPROVAL",
  "approvalRoute": ["SUPERVISOR"],
  "nextApprover": "SUPERVISOR"
}
```

- 種別、状態、役割は、列挙の値の名前を、大文字と下線の形（`PendingApproval` は `PENDING_APPROVAL`）に変換して表す。
- 金額は整数、日付は `yyyy-MM-dd` の形で表す。
- 承認ルートは、役割の名前を承認の順序に並べた配列で表す。
- 次の承認者がいない場合、`nextApprover` は `null` とする。

## 4. 失敗の応答

失敗の応答は、Problem Details（RFC 9457）の形式とします。`type` は、応答に含めません。`title` は HTTP の理由句とします（Java 版 D-062）。422 の理由句は、RFC 9110 に従い `Unprocessable Content` とします。

| 失敗 | 状態コード | `title` | 追加する情報 | 対応するフロー |
|---|---|---|---|---|
| 申請を受け付けない（`ClaimRejectedException`） | 422 | Unprocessable Content | `reason` に受け付けない理由、`detail` に通知する文面 | REQ-1-E1 から REQ-1-E4、REQ-4-E3 |
| 操作を受け付けない（`OperationNotAllowedException`） | 409 | Conflict | なし。文面は含めない | REQ-2 から REQ-7 の例外フロー（REQ-4-E3 を除く） |
| 経費申請が存在しない（`ExpenseClaimNotFoundException`） | 404 | Not Found | なし | REQ-5-E1 |
| 入力の形式の誤り | 400 | Bad Request | なし。文面は定めない | REQ-1-E5 |
| システムの内部のエラー（`InternalException`）と、扱っていない例外 | 500 | Internal Server Error | `detail` に利用者に向けた固定の文面 | なし（技術的な異常） |

`reason` は、`ReasonName` で取得した名前（`ReceiptRequired`）を、列挙の値と同じ形（`RECEIPT_REQUIRED`）に変換した値とします。`detail` は、`Message` で取得した文面とします。`ApiExceptionHandler` は、`RejectionReason` を参照しません（CS-022）。

409 では、「次の承認者でない」と「状態が異なる」を区別しません。

### 入力の形式の誤り（400）

次の場合を、入力の形式の誤りとします。

- 経費申請の内容の項目（種別、金額、発生日、摘要、領収書の有無）のいずれかが入力されていない。摘要が空の場合を含む。
- 規程にない種別が指定された。
- 項目の値の型または形式が、「3. 本文の形式」と異なる。

検証の方法は、次のとおりです（CS-057、CS-058）。

| 対象 | 方法 |
|---|---|
| 必須の項目 | `ClaimContentRequest` の項目を null を許す型とし、`[Required]` を付ける |
| 空の摘要 | 長さ0の文字列だけを空とする（Java 版 D-066）。`[Required(AllowEmptyStrings = true)]` と `[MinLength(1)]` を付ける。空白だけの摘要は受け付ける |
| 規程にない種別 | `UpperSnakeCaseEnumConverter<T>` が、申請 API の表記と完全に一致する文字列だけを受け付ける。数値、小文字、複数の名前の組み合わせは受け付けない |

検証は、ユースケースを呼び出す前に行います。そのため、入力の形式の誤りと業務上の失敗の両方に該当する場合は、400 になります。

`ClaimContentRequest` は、コンストラクタではなく、プロパティで項目を定義する `record` とします。コンストラクタで定義すると、必須の指定が OpenAPI の仕様に現れないためです。

### システムの内部のエラー（500）

`ApiExceptionHandler` は、システムの内部のエラー（`InternalException`）と、扱っていない例外を、同じ 500 の Problem Details に変換します（Java 版 D-072、D-097）。

- `detail` は、利用者に向けた次の固定の文面とします。例外の種類や原因によらず、同じ文面とします。

  > システムでエラーが発生したため、処理を完了できませんでした。

- この文面は、受け入れ基準で定めた業務の規則ではなく、技術的な異常を利用者に伝えるために、この文書で定めます。
- 例外の内容（例外のメッセージ、原因の例外のメッセージ、SQL、表の名前などのデータベースの詳細）は、応答に含めません。
- 原因は、`ILogger` で、Error のレベルでログに出力します。ログの文は「システムの内部のエラー」とし、例外を渡します。ログの出力は `ApiExceptionHandler` だけで行います。
- プレゼンテーション層は、Entity Framework Core のデータベースへのアクセスの例外の型を参照しません。

### 技術的な異常

次の場合は、受け入れ基準で定めた業務の規則ではなく、技術的な異常への対処です。400、409、404 は、コントローラの結合テストのシナリオで検証します。500 は、MSTest のテスト（`ApiExceptionHandlerInternalErrorTest`）で検証します。

| 場合 | 状態コード |
|---|---|
| ヘッダー `X-Employee-Id` が指定されていない | 400 |
| 登録されていない社員が指定された | 409（操作を受け付けない） |
| 経費申請の識別子の形式が誤っている | 404（存在しない経費申請として扱う） |
| データベースへのアクセスの失敗、データの不整合 | 500（システムの内部のエラー） |

経費申請の識別子の形式は、パスの制約 `{id:guid}` で検証します（CS-059）。

## 5. OpenAPI

申請 API の仕様を、コントローラから OpenAPI の形式で生成し、Swagger UI から操作できるようにします。ライブラリは `Swashbuckle.AspNetCore` と `Swashbuckle.AspNetCore.Annotations` を使用します（CS-054）。

| 項目 | 内容 |
|---|---|
| 仕様 | `/v3/api-docs`（OpenAPI 3.1、JSON）。Java 版と同じパスとする（CS-056） |
| Swagger UI | `/swagger-ui.html`（`/swagger-ui/index.html` に転送する）。Java 版と同じパスとする（CS-056） |
| 有効にする条件 | 常に有効にする。学習用のサンプルであり、本番の環境を持たないためである |
| API の題名と版 | 「申請 API」、`0.0.1` |
| タグ | 「経費申請」 |

### 説明の記述

- OpenAPI の属性（`Swashbuckle.AspNetCore.Annotations`）は、プレゼンテーション層だけで使用します。この規則は、`LayerDependencyTest` で検証します。
- 説明の文面は、Java 版の `ExpenseClaimApi` と同じとします。`Summary` は、要件定義のユースケースの名前と番号とします（例：「経費申請を承認する（REQ-2）」）。業務の規則（金額の境界など）は記述せず、要件定義の番号を示します。
- 要求と応答の本文の各項目には、対訳表の用語で短い説明を付けます。要求の本文の金額と摘要には、例の値（`3000`、「顧客訪問の交通費」）を付けます。
- ヘッダー `X-Employee-Id` は、参照するを除く6つの操作に、必須で記述します。例の値は、サンプルの社員（申請、再申請、取下げは `E001`、承認と差戻しは `E002`、精算は `E004`）とします。

### 操作ごとの応答

応答の状態コードは、「4. 失敗の応答」の実装と一致させます。失敗の応答は `application/problem+json` として記述します。

| 操作 | 成功 | 400 | 404 | 409 | 422 | 500 |
|---|---|---|---|---|---|---|
| 申請する | 201 | ○ | | ○ | ○ | ○ |
| 承認する、差し戻す、取り下げる、精算する | 200 | ○ | ○ | ○ | | ○ |
| 修正して再申請する | 200 | ○ | ○ | ○ | ○ | ○ |
| 参照する | 200 | | ○ | | | ○ |

422 の本文の `reason` と `detail` は、専用のスキーマを設けず、応答の説明に記述します。

生成された仕様は、MSTest のテスト `ExpenseClaimControllerOpenApiTest` で検証します。操作、応答、ヘッダー、本文の型のほかに、要求の本文と、ヘッダー `X-Employee-Id` の例の値も検証します（CS-062）。

## 6. Java 版との差

Java 版と C# 版に同じ要求を送り、応答を照合しました（CS-053）。.feature と、この文書の「2. API」から「4. 失敗の応答」に記述した入力では、状態コードと本文が一致します。次の差があります。

### 受け付ける入力の差

いずれも、要件定義と .feature に記述のない入力です。C# 版は、「3. 本文の形式」と異なる値を、入力の形式の誤り（400）とします。

| 入力 | Java 版 | C# 版 |
|---|---|---|
| 種別に、列挙の値の番号（`0`、`"0"`）を指定した | 201（番号の種別として扱う） | 400 |
| 種別の前後に空白がある | 201 | 400 |
| 金額に小数（`3000.5`、`3000.0`）を指定した | 201（小数点以下を切り捨てる） | 400 |
| 発生日に、時刻の付いた文字列、または年月日の配列を指定した | 201 | 400 |
| 発生日に、数値を指定した | 日付として扱う（`20270910` は、未来の日付として 422） | 400 |
| 摘要に、数値または真偽値を指定した | 201（文字列に変換する） | 400 |
| 領収書の有無に、文字列（`"true"`、`"false"`、`"TRUE"`）または数値（`0`、`1`）を指定した | 201 | 400 |
| ヘッダー `X-Employee-Id` の値が、空または空白だけである | 409 | 400 |
| 経費申請の識別子に、ハイフンがない、または波かっこが付いている | 404 | 200（同じ識別子として扱う） |
| ヘッダー `X-Employee-Id` の未指定と、識別子の形式の誤りの両方に該当する | 400 | 404（CS-059） |
| パスの末尾に `/` がある、パスの大文字と小文字が異なる | 404 | 受け付ける |
| `Accept` に、JSON 以外の形式だけを指定した | 406 | 200（JSON で返す） |

金額を整数の文字列（`"3000"`）で指定した場合は、どちらの版も受け付けます。

### 応答の形式の差

| 項目 | Java 版 | C# 版 |
|---|---|---|
| 400、405、415 と、パスが一致しない 404 の `detail` | Spring が作成した英語の文面を含む | 含めない |
| `Content-Type` | `application/json` など | `application/json; charset=utf-8` など |

### OpenAPI の仕様の差

| 項目 | Java 版 | C# 版 |
|---|---|---|
| Problem Details のスキーマの名前 | `ProblemDetail` | `ProblemDetails` |
| 種別、状態、役割の列挙 | 項目ごとに値を並べる | 独立したスキーマとし、項目から参照する |
| `servers` | 含む | 含まない |
| 要求の本文の例を示す項目の名前（例の値は同じ） | `example` | `examples`（OpenAPI 3.1 の標準の項目。配列） |
