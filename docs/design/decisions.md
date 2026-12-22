# 設計判断の記録

C# 版の設計上の判断と、その理由を記録します。「なぜそのようにしたか」を残すことで、AI と開発者が同じ前提で作業できます。

記録するのは、C# 版で新しく定めた判断と、Java 版から変えた判断だけです。この文書に記録のない事項は、Java 版の設計判断（Java 版のリポジトリの `docs/design/decisions.md`）に従います。

## 記録の形式

| 項目 | 内容 |
|---|---|
| 番号 | CS-001 から連番 |
| 日付 | 判断した日 |
| 判断 | 何をどのように定めたか |
| 理由 | そのように定めた理由 |
| 関連 | 関連する Java 版の設計判断、シナリオ、文書 |

Java 版の設計判断は、「Java 版 D-094」の形で参照します。内容は転記しません。`.feature` のコメントにある「D-」で始まる番号は、Java 版の設計判断を指します。

## 記録

| 番号 | 日付 | 判断 | 理由 | 関連 |
|---|---|---|---|---|
| CS-001 | 2026年12月22日 | .NET 10 を使用する。 | 長期サポートの版であるためである。 | `Directory.Build.props` |
| CS-002 | 2026年12月22日 | Java 版とは別のリポジトリにする。 | 言語ごとにリポジトリを分け、それぞれのリポジトリを単独で使用できるようにするためである。 | `README.md` |
| CS-003 | 2026年12月22日 | 言語に依存しない文書（経費精算規程、要件定義、ユビキタス言語）と `features/` は、Java 版からコピーする。.feature は、1行も変更しない。 | 同じ .feature を、別の言語で実行できることを示すためである。コピーするのは、それぞれのリポジトリを単独で使用できるようにするためである。経費精算規程は、要件定義が参照する原文であるため、あわせてコピーする。 | `features/`、`docs/requirements/`、`docs/shared/ubiquitous-language.md` |
| CS-004 | 2026年12月22日 | 層ごとにプロジェクトを分ける（Domain、Application、Infrastructure、Presentation、Shared）。 | C# で一般的な構成である。参照に含まれない層への依存を、ビルドの時点で防げる。 | `architecture.md`「2. プロジェクトの構成」、Java 版 D-068 |
| CS-005 | 2026年12月22日 | 変換のインターフェイスは、Java 版と同じ2つ（変換だけのものと、復元を加えたもの）にする。 | 言語を変更しても、構造が変わらないことを示すためである。 | Java 版 D-093 |
| CS-006 | 2026年12月22日 | Factory の実装は Domain のプロジェクトの中に置き、集約のコンストラクタは `internal` にする。 | Java 版の、集約のコンストラクタを外部に公開しない設計に対応させるためである。C# には、Java の package-private と同じ範囲の指定がない。`internal` は Domain のプロジェクトの全体から呼び出せるため、呼び出し元の制限は `LayerDependencyTest` で検証する。 | Java 版 D-094 |
| CS-007 | 2026年12月22日 | ライブラリは、ASP.NET Core、Entity Framework Core と SQLite（メモリ上）、Reqnroll と MSTest、ArchUnitNET を使用する。 | Java 版のライブラリ（Spring Boot、JPA と H2、Cucumber と JUnit、ArchUnit）に対応する役割のライブラリを選定した。MSTest は、Microsoft が提供する標準のテストフレームワークであり、企業の業務システムの開発者になじみがあるためである。 | `README.md` |
| CS-008 | 2026年12月22日 | 層の構成、責務の分担、テストの構成（テストの対象のクラスと .feature の1対1の対応、単体テストと結合テストの区別）は、Java 版と同じにする。テストドライバ（`<対象のクラス>Test`）は作成しない。 | 言語を変更しても、層の構成、責務の分担、テストの構成が変わらないことを示すためである。Reqnroll は .feature からテストのクラスを生成するため、Java 版のテストドライバにあたるクラスは不要である。 | Java 版 D-076、D-077 から D-080 |
| CS-009 | 2026年12月22日 | アプリケーションの起動と、依存性の注入の設定は、6つ目のプロジェクト `Fullness.Expense.Host` に置く。 | 起動と設定は、すべての層を参照する。プレゼンテーション層に置くと、インフラストラクチャ層への参照が必要になり、層の依存の規則をビルドの時点で守れない。 | CS-004、Java 版の `config` |
| CS-010 | 2026年12月22日 | Java 版のパッケージ `jp.co.fullness.expense` に、名前空間 `Fullness.Expense` を対応させる。その下の名前は、Java 版と同じ単数形とする（`domain.model` は `Domain.Model`）。ただし、例外の名前空間は `Exceptions` とする（CS-020）。 | Java 版のパッケージと .feature のフォルダに、1対1で対応させられる。 | `architecture.md`「3. 名前空間の構成」、CS-020 |
| CS-011 | 2026年12月22日 | インターフェイスの名前には `I` を付ける（`IAdapter`、`IBidirectionalAdapter` など）。メソッドの名前は、大文字で始める（`Convert`、`Restore`）。 | C# の慣例に従う。`Factory` などのインターフェイスの名前が、名前空間の末尾の名前と重なることも避けられる。 | CS-005、Java 版 D-093、D-094 |
| CS-012 | 2026年12月22日 | リポジトリの実装のクラスは、`EfExpenseClaimRepository`、`EfEmployeeRepository` とする。.feature（`JpaExpenseClaimRepository.feature`、`JpaEmployeeRepository.feature`）は、名前と内容を変更しない。この2つは、クラスと .feature の名前を一致させる規則の例外とする。 | C# 版は JPA を使用しないため、`Jpa` で始まる名前は実態と合わない。.feature は変更しないと定めている（CS-003）。 | Java 版 D-076、D-078 |
| CS-013 | 2026年12月22日 | 列挙の値の名前は、`PendingApproval` の形とする。申請 API では、`PENDING_APPROVAL` の形に変換する。変換の置き場所は、段階2以降で定める。 | C# の慣例に従う。.feature は、申請 API の値を `PENDING_APPROVAL` の形で照合する。 | `ExpenseClaimController.feature` |
| CS-014 | 2026年12月22日 | テストの設計の文書（`testing.md`）は、段階2で作成する。段階1では、テストのプロジェクトの構成だけを `architecture.md` に記述する。 | ステップ定義の構成と状態の共有の方法は、最初のシナリオを実装する段階2で定まる。 | `architecture.md`「4. テストのプロジェクトの構成」 |
| CS-015 | 2026年12月22日 | OpenAPI の仕様と Swagger UI を、Java 版に合わせて含める。使用するライブラリは、段階5で選ぶ。 | Java 版と同じ範囲の機能とするためである。 | Java 版 D-074 |
| CS-016 | 2026年12月22日 | 設計判断の番号は、`CS-001` からの連番とする。 | .feature のコメントに、Java 版の設計判断の番号（D-054）がある。C# 版でも「D-」を使用すると、別の判断を指すことになる。 | `FindExpenseClaimInteractor.feature` |
| CS-017 | 2026年12月22日 | テストのプロジェクトを、層ごとに分ける。共通のパラメータ型と値の変換は `Fullness.Expense.Tests.Common` に、層の依存の検証は `Fullness.Expense.Architecture.Tests` に置く。 | Reqnroll には、Cucumber の glue にあたる指定がなく、同じプロジェクトのステップ定義がすべて有効になる。同じステップ文が複数の層にあるため、1つのプロジェクトにすると、ステップ定義が重複して失敗する。 | Java 版 D-076、D-083 |
| CS-018 | 2026年12月22日 | .feature は、Java 版と同じくリポジトリの直下の `features/` に置き、各テストのプロジェクトから `ReqnrollFeatureFiles` で参照する。生成されるコードは、`ReqnrollUseIntermediateOutputPathForCodeBehind` を `true` にして、`obj/` に出力する。 | 既定の設定では、生成されるコードが `features/` の中に出力される。`features/` を、Java 版と同じ内容に保つためである。 | `Directory.Build.props`、CS-003 |
| CS-019 | 2026年12月22日 | ライブラリの版は、`Directory.Packages.props` で一括して管理する。ライブラリは、使用する段階で加える。Entity Framework Core と `Microsoft.AspNetCore.Mvc.Testing` は、10 系の最新の安定版を使用する。 | 複数のプロジェクトで、同じ版を使用できる。Entity Framework Core と `Microsoft.AspNetCore.Mvc.Testing` の 11 系は、.NET 11 だけに対応する。 | CS-001、CS-007 |
| CS-020 | 2026年12月22日 | CS-010 の例外として、例外の名前空間を `Domain.Exceptions`、`Application.Exceptions`、`Shared.Exceptions` とする。`Presentation.Controller` と `Host` の名前空間は変更しない。 | 名前空間を `Exception` とすると、.NET の型 `System.Exception` と名前が重なる。試作では、Domain、Application、Shared のすべての名前空間と、名前空間をテストの対象のクラスに揃える `Domain.Tests`、`Application.Tests` で、例外のクラスの継承（`: Exception`）と `catch (Exception)` が、コンパイルエラー `CS0118` になった。`Exceptions` に改めると、エラーにならないことを確認した。`Controller` は、プレゼンテーション層で `Controller` を継承すると `CS0118` になるが、申請 API のコントローラは `ControllerBase` を継承するため、影響しない。`Host` は、`Fullness.Expense` の配下で `Host.CreateDefaultBuilder()` と記述すると `CS0234` になるが、起動には `WebApplication` を使用するため、影響しない。 | CS-009、CS-010、`architecture.md`「3. 名前空間の構成」 |
