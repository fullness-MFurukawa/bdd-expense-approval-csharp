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
| CS-013 | 2026年12月22日 | 列挙の値の名前は、`PendingApproval` の形とする。申請 API では、`PENDING_APPROVAL` の形に変換する。変換は、プレゼンテーション層が行う（CS-022）。受け付けない理由（`RejectionReason`）は列挙ではないが、値の名前は同じ形とする（CS-021）。 | C# の慣例に従う。.feature は、申請 API の値を `PENDING_APPROVAL` の形で照合する。 | `ExpenseClaimController.feature` |
| CS-014 | 2026年12月22日 | テストの設計の文書（`testing.md`）は、段階2で作成する。段階1では、テストのプロジェクトの構成だけを `architecture.md` に記述する。 | ステップ定義の構成と状態の共有の方法は、最初のシナリオを実装する段階2で定まる。 | `architecture.md`「4. テストのプロジェクトの構成」 |
| CS-015 | 2026年12月22日 | OpenAPI の仕様と Swagger UI を、Java 版に合わせて含める。使用するライブラリは、段階5で選ぶ。 | Java 版と同じ範囲の機能とするためである。 | Java 版 D-074 |
| CS-016 | 2026年12月22日 | 設計判断の番号は、`CS-001` からの連番とする。 | .feature のコメントに、Java 版の設計判断の番号（D-054）がある。C# 版でも「D-」を使用すると、別の判断を指すことになる。 | `FindExpenseClaimInteractor.feature` |
| CS-017 | 2026年12月22日 | テストのプロジェクトを、層ごとに分ける。共通のパラメータ型と値の変換は `Fullness.Expense.Tests.Common` に、層の依存の検証は `Fullness.Expense.Architecture.Tests` に置く。 | Reqnroll には、Cucumber の glue にあたる指定がなく、同じプロジェクトのステップ定義がすべて有効になる。同じステップ文が複数の層にあるため、1つのプロジェクトにすると、ステップ定義が重複して失敗する。 | Java 版 D-076、D-083 |
| CS-018 | 2026年12月22日 | .feature は、Java 版と同じくリポジトリの直下の `features/` に置き、各テストのプロジェクトから `ReqnrollFeatureFiles` で参照する。生成されるコードは、`ReqnrollUseIntermediateOutputPathForCodeBehind` を `true` にして、`obj/` に出力する。 | 既定の設定では、生成されるコードが `features/` の中に出力される。`features/` を、Java 版と同じ内容に保つためである。 | `Directory.Build.props`、CS-003 |
| CS-019 | 2026年12月22日 | ライブラリの版は、`Directory.Packages.props` で一括して管理する。ライブラリは、使用する段階で加える。Entity Framework Core と `Microsoft.AspNetCore.Mvc.Testing` は、10 系の最新の安定版を使用する。 | 複数のプロジェクトで、同じ版を使用できる。Entity Framework Core と `Microsoft.AspNetCore.Mvc.Testing` の 11 系は、.NET 11 だけに対応する。 | CS-001、CS-007 |
| CS-020 | 2026年12月22日 | CS-010 の例外として、例外の名前空間を `Domain.Exceptions`、`Application.Exceptions`、`Shared.Exceptions` とする。`Presentation.Controller` と `Host` の名前空間は変更しない。 | 名前空間を `Exception` とすると、.NET の型 `System.Exception` と名前が重なる。試作では、Domain、Application、Shared のすべての名前空間と、名前空間をテストの対象のクラスに揃える `Domain.Tests`、`Application.Tests` で、例外のクラスの継承（`: Exception`）と `catch (Exception)` が、コンパイルエラー `CS0118` になった。`Exceptions` に改めると、エラーにならないことを確認した。`Controller` は、プレゼンテーション層で `Controller` を継承すると `CS0118` になるが、申請 API のコントローラは `ControllerBase` を継承するため、影響しない。`Host` は、`Fullness.Expense` の配下で `Host.CreateDefaultBuilder()` と記述すると `CS0234` になるが、起動には `WebApplication` を使用するため、影響しない。 | CS-009、CS-010、`architecture.md`「3. 名前空間の構成」 |
| CS-021 | 2026年12月22日 | 受け付けない理由（`RejectionReason`）は、`enum` ではなく、`private` のコンストラクタを持つクラスとする。4つの値を `static readonly` で定義し、それぞれが名前（`Name`）と通知する文面（`Message`）を保持する。 | C# の `enum` は、値に文面を持たせられない。クラスとすることで、Java 版と同じく、理由と文面を1つの型が保持できる。文面のない値と、4つ以外の値を作れない。 | `domain.md`「受け付けない理由の表現」、Java 版 D-006、D-013 |
| CS-022 | 2026年12月22日 | `ClaimRejectedException` の `ReasonName` は、`ReceiptRequired` の形の名前を返す。列挙の値と、受け付けない理由の名前の、申請 API の形（`RECEIPT_REQUIRED`）への変換は、プレゼンテーション層が行う。 | 申請 API の表記は、プレゼンテーション層の関心事である。ドメイン層に、申請 API の表記を持たせない。 | CS-013、Java 版 D-096 |
| CS-023 | 2026年12月22日 | Java 版の `@DomainService` と `@DomainFactory` に対応する属性（`DomainServiceAttribute`、`DomainFactoryAttribute`）を、ドメイン層で定義する。依存性の注入への登録は、属性をもとに、`Host.Config` が行う。登録の処理は、最初に使用する段階（Factory は段階3、ドメインサービスは段階4）で作成する。 | ドメイン層を ASP.NET Core に依存させずに、Java 版と同じ構造を保てる。 | CS-009、Java 版 D-045、D-094 |
| CS-024 | 2026年12月22日 | `ExpenseClaim` の単体テストでは、ドメインサービスを継承したクラスをテストダブルとする。上書きする処理（`ApprovalRoutePolicy.Decide`、`SubmissionPolicy.Validate`）は `virtual` とする。モックのライブラリは使用しない。 | C# のメソッドは、既定では上書きできない。`virtual` がない場合は、コンパイルエラー `CS0506` になることを試作で確認した。継承による方法は Java 版と同じ構造であり、インターフェイスやライブラリを増やさずに済む。 | `testing.md`「2. 層ごとのテストの水準」、Java 版 D-077 |
| CS-025 | 2026年12月22日 | 経費申請の Factory の実装の名前は、`ExpenseClaimFactory` とする。 | インターフェイスの名前に `I` を付けるため（CS-011）、`Impl` を付けなくても区別できる。 | CS-006、CS-011、Java 版 D-094 |
| CS-026 | 2026年12月22日 | リポジトリの処理（`Save`、`FindById`）は、同期の処理とする。 | Java 版と構造が揃い、ユースケースの処理を `Execute` とする規則とも整合する。 | `domain.md`「リポジトリ」、Java 版 D-046 |
| CS-027 | 2026年12月22日 | 承認ルート（`ApprovalRoute`）に、役割の並びを順序を含めて比較する等価性を定義する。 | C# の `record` は、リストの項目を参照で比較する。Java 版の `record` は、リストの中身で比較する。値オブジェクトとして、Java 版と同じ振る舞いにするためである。 | `domain.md`「値オブジェクトの等価性」、Java 版 D-009 |
| CS-028 | 2026年12月22日 | 単体テストのステップ定義の間で共有する状態のクラスは、`UnitScenarioContext` とする。共有には、Reqnroll の標準の機能を使用する。 | Java 版と同じ `ScenarioContext` とすると、Reqnroll の同じ名前の型と区別できず、コンパイルエラー `CS0104` になることを試作で確認した。 | `testing.md`「5. ステップ定義」、Java 版 D-083 |
| CS-029 | 2026年12月22日 | ステップの値を変換するメソッドの名前は、`ToExpenseType` のように `To` で始める。 | Java 版の名前（`expenseType`）を大文字で始めると、型の名前（`ExpenseType`）と重なり、コンパイルエラー `CS0119` になることを試作で確認した。 | CS-011、対訳表「パラメータ型」、Java 版 D-083 |
| CS-030 | 2026年12月22日 | Java 版のクラス図のうち、概念のクラス図（`domain-model.png`）だけをコピーする。Java のクラス名で示した `domain-classes.png` と `domain-factory-repository.png` はコピーせず、開発者が C# 版の図を作成するまで、表で記述する。 | 概念のクラス図は、ユビキタス言語の用語で示した図であり、言語に依存しない。ほかの2つは、C# 版のクラス名、型、メソッド名と一致しない。 | `domain.md`「クラスの構成」 |
| CS-031 | 2026年12月22日 | 承認ルート（`ApprovalRoute`）の等価性は、.feature ではなく、MSTest のテスト `ApprovalRouteEqualityTest` で検証する。役割の並びが同じ場合に等しいこと、順序、種類、数が異なる場合に等しくないこと、等しい場合にハッシュ値が一致することを検証する。MSTest のテストのクラスの名前は `<対象のクラス><検証の内容>Test` とし、対象のクラスと同じ名前空間に置く。 | 等価性を役割の数だけの比較に弱めた誤りが、`features/domain/` のシナリオで検出されなかった。等価性は、C# の `record` の仕様に対応するために定義したもので（CS-027）、業務の振る舞いではない。.feature は、Java 版と同じ内容に保つ。`ApprovalRouteTest` とすると、Java 版のテストドライバの名前と同じになり、役割を区別できない。 | CS-008、CS-027、`testing.md`「6. MSTest のテスト」 |
| CS-032 | 2026年12月22日 | 再申請の内容（発生日、摘要、領収書の有無）の変更の検証は、MSTest のテストを追加せず、Java 版の .feature で対応し、C# 版に反映する予定である。対応の内容と時期は、別に定める。 | `ExpenseClaim.Resubmit` に、発生日、摘要、領収書の有無を変更しない誤りを入れて確認したところ、`features/domain/` のシナリオで検出されなかった。Java 版と共通の .feature の検証の漏れであるためである。 | `features/domain/model/ExpenseClaim.feature`、`testing.md`「7. ステップ定義を作成した際の確認」 |
| CS-033 | 2026年12月22日 | `ExpenseClaimFactory` が承認の記録を複製することは、テストで検証しない。複製する実装は変更しない。 | `ExpenseClaimFactory` に、承認の記録を複製しない誤りを入れて確認したところ、`features/domain/` のシナリオで検出されなかった。承認の記録の複製は、実装の安全性に関する性質であり、業務の振る舞いではない。Java 版にも、対応する検証はない。 | `domain.md`「経費申請の識別子と復元」、`testing.md`「7. ステップ定義を作成した際の確認」 |
| CS-034 | 2026年12月22日 | 承認ルートと承認の記録は、Java 版と同じく、経費申請とは別の表に、1件ずつ順序とともに保存する（`OwnsMany`、`ApproverRoleEntity`）。表の名前も、Java 版と同じにする。 | 1つの列に JSON で保存する方法でも、`features/infrastructure/` のシナリオは成功することを試作で確認したが、表の構成が Java 版と異なる。Entity Framework Core には、JPA の `@ElementCollection` と `@OrderColumn` にあたる、列挙の値の並びを別の表に保存する指定がないため、1件を表すクラスを設ける。 | `infrastructure.md`「2.」「3. データベース」、Java 版 D-063 |
| CS-035 | 2026年12月22日 | Spring Data JPA の2つのインターフェイスには、1つのクラス `ExpenseDbContext`（`Infrastructure.Repository`）を対応させる。インフラストラクチャ層は `Microsoft.EntityFrameworkCore.Relational` を使用し、`Microsoft.EntityFrameworkCore.Sqlite` は Host だけに加える。 | Entity Framework Core では、`DbContext` が、すべての表への対応づけと、データベースへの反映を担当する。データベースの製品の選択は設定の関心事であり、Host に限ることで、インフラストラクチャ層が SQLite に依存しない。 | `infrastructure.md`「1. 構成」、CS-007、CS-009、CS-019 |
| CS-036 | 2026年12月22日 | リポジトリの実装の `Save` は、保存済みの内容を取得して取り除き（`Remove`）、変換した内容を加え（`Add`）、`SaveChanges` で直ちに反映する。 | Java 版の `saveAndFlush` に対応させる。`Update` だけで上書きする方法では、保存済みの経費申請の承認の記録を加えるシナリオと減らすシナリオが失敗することを、試作で確認した。取り除いて加える方法では、Entity Framework Core 用のクラスに、値を変更する処理を公開せずに済む。 | `infrastructure.md`「保存する処理」、Java 版 D-072 |
| CS-037 | 2026年12月22日 | メモリ上の SQLite は、名前を付けた共有のデータベースとし、保持するための接続を1つ、アプリケーションの終了まで開いたままにする。`ExpenseDbContext` は、それぞれ別の接続を開く。 | メモリ上のデータベースは、接続を閉じると消えるためである。1つの接続を全体で共有する方法では、並列に保存と取得を行うと失敗することを、試作で確認した（400回のうち399回）。共有のデータベースでは、失敗しなかった。 | `infrastructure.md`「接続を保つ方法」、CS-007 |
| CS-038 | 2026年12月22日 | リポジトリの実装は、`DbUpdateException` と `DbException` を `InternalException` に変換する。データベースの値を列挙の値に変換できない場合などの `InvalidOperationException` は、変換しない。 | `Save` は、保存済みの内容の取得で `DbException`、反映で `DbUpdateException` が発生するため、両方を変換する。`InvalidOperationException` は、プログラムの誤りでも発生し、区別できない。変換しない例外も、プレゼンテーション層で 500 の応答になる。 | `infrastructure.md`「データベースへのアクセスのエラー」、Java 版 D-072、D-075 |
| CS-039 | 2026年12月22日 | 例外の変換の MSTest のテスト（`EfExpenseClaimRepositoryExceptionTest`、`EfEmployeeRepositoryExceptionTest`）は、モックを使用せず、実物の SQLite で失敗を発生させる。反映の失敗は、`INSERT` を中断するトリガーで、取得の失敗は、表の削除で発生させる。リポジトリの実装ごとに、`Save` の反映、`Save` の取得、`FindById` の3件とする。 | モックのライブラリを増やさずに、実際に発生する例外の型を確かめられる。Java 版は2件ずつであるが、`Save` で変換する例外の一方を外す誤りは、それぞれ別のテストでしか検出できないことを、試作で確認した。 | CS-024、CS-031、CS-038、Java 版 D-084 |
| CS-040 | 2026年12月22日 | リポジトリの実装の結合テストでは、`RepositoryTestConfiguration` が、本番と同じ `Host.Config` の登録を使用して、シナリオごとに依存性の注入とデータベースを構築する。保存と取得は、それぞれ別のスコープで実行する。Reqnroll の依存性の注入のプラグインは使用しない。 | ライブラリを増やさずに、保存と取得のスコープを明示できる。1つのスコープを使い続けると、取得が `ExpenseDbContext` の中のオブジェクトを返し、`SaveChanges` を呼び出さない誤りを検出できないことを、試作で確認した。 | `testing.md`、CS-017、CS-028、Java 版 D-078 |
| CS-041 | 2026年12月22日 | `SampleEmployeeLoader` は段階3で作成し、`Program.cs` が、表を作成した後に `Load` を呼び出す。 | `architecture.md` で、インフラストラクチャ層に置くと定めている。起動の処理の順序（表の作成、社員の登録）を、`Program.cs` で明示できる。 | `infrastructure.md`「4. サンプルの社員」、CS-009、Java 版 D-057、D-063 |
| CS-042 | 2026年12月22日 | 次の3つは、テストで検証しない。(1) Adapter の `Convert` と `Restore` の両方で、上長と部門長を同じように入れ替える誤り。(2) `Restore` で、承認ルートと承認の記録を順序で並べる処理の欠落。(3) 列挙の値を、名前ではなく数値で保存する誤り。(2) の並べる処理は、実装に残す。 | 試作で誤りを入れて確認したところ、`features/infrastructure/` のシナリオで検出されなかった。いずれも、保存した内容を同じ内容で取得できるため、保存の内部の形に関する性質であり、業務の振る舞いではない。(2) は、SQLite が主キーの順に返すことで成功するが、順序は保証されない。 | `infrastructure.md`「2.」、CS-033、`testing.md`「7. ステップ定義を作成した際の確認」 |
