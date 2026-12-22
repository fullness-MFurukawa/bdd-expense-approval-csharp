using System.Text.RegularExpressions;
using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Fluent.Syntax.Elements.Types;
using ArchUnitNET.Loader;
using Fullness.Expense.Application.UseCase;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Host.Config;
using Fullness.Expense.Infrastructure.Repository;
using Fullness.Expense.Presentation.Controller;
using Fullness.Expense.Shared.Adapter;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace Fullness.Expense;

/// <summary>
/// 層の依存を検証する（architecture.md「層の依存の検証」、CS-063）。
/// </summary>
/// <remarks>
/// 検証の対象は、src/ のプロジェクトだけとする。
/// 「〜だけに依存する」規則は、許す名前空間の外の型に依存しないことで記述する。
/// OnlyDependOn は、読み込んでいない外部のライブラリへの依存を検出しないため、使用しない。
/// </remarks>
[TestClass]
public class LayerDependencyTest
{
    private const string Domain = "Fullness.Expense.Domain";
    private const string Application = "Fullness.Expense.Application";
    private const string Infrastructure = "Fullness.Expense.Infrastructure";
    private const string Presentation = "Fullness.Expense.Presentation";
    private const string Shared = "Fullness.Expense.Shared";

    /// <summary>.NET の標準ライブラリ</summary>
    private const string StandardLibrary = "System";

    /// <summary>OpenAPI の属性</summary>
    private const string OpenApiAnnotations = "Swashbuckle.AspNetCore.Annotations";

    private static readonly Architecture Architecture = new ArchLoader().LoadAssemblies(
        typeof(ExpenseClaim).Assembly,
        typeof(ISubmitExpenseClaimUseCase).Assembly,
        typeof(ExpenseDbContext).Assembly,
        typeof(ExpenseClaimController).Assembly,
        typeof(IAdapter<,>).Assembly,
        typeof(PresentationConfiguration).Assembly).Build();

    /// <summary>ドメイン層は、ASP.NET Core と Entity Framework Core に依存しない。</summary>
    [TestMethod]
    public void DomainDoesNotDependOnAspNetCoreOrEntityFrameworkCore() =>
        Check(TypesIn(Domain).Should().NotDependOnAny(
            Inside("Microsoft.AspNetCore", "Microsoft.EntityFrameworkCore")));

    /// <summary>ドメイン層は、.NET の標準ライブラリと、ドメイン層自身だけに依存する。</summary>
    [TestMethod]
    public void DomainDependsOnlyOnStandardLibraryAndItself() =>
        Check(TypesIn(Domain).Should().NotDependOnAny(Outside(StandardLibrary, Domain)));

    /// <summary>プレゼンテーション層は、インフラストラクチャ層に依存しない。</summary>
    [TestMethod]
    public void PresentationDoesNotDependOnInfrastructure() =>
        Check(TypesIn(Presentation).Should().NotDependOnAny(Inside(Infrastructure)));

    /// <summary>プレゼンテーション層は、アプリケーション層のインタラクターに依存しない。</summary>
    [TestMethod]
    public void PresentationDoesNotDependOnInteractor() =>
        Check(TypesIn(Presentation).Should().NotDependOnAny(Inside($"{Application}.Interactor")));

    /// <summary>
    /// プレゼンテーション層は、ドメイン層の Model、Service、Repository、Factory に依存しない。
    /// </summary>
    [TestMethod]
    public void PresentationDoesNotDependOnDomainModel() =>
        Check(TypesIn(Presentation).Should().NotDependOnAny(
            Inside($"{Domain}.Model", $"{Domain}.Service", $"{Domain}.Repository", $"{Domain}.Factory")));

    /// <summary>プレゼンテーション層は、アプリケーション層の Adapter に依存しない。</summary>
    [TestMethod]
    public void PresentationDoesNotDependOnApplicationAdapter() =>
        Check(TypesIn(Presentation).Should().NotDependOnAny(Inside($"{Application}.Adapter")));

    /// <summary>プレゼンテーション層は、トランザクションの管理のインターフェイスに依存しない。</summary>
    [TestMethod]
    public void PresentationDoesNotDependOnTransaction() =>
        Check(TypesIn(Presentation).Should().NotDependOnAny(Inside($"{Application}.Transaction")));

    /// <summary>プレゼンテーション層以外のクラスは、OpenAPI の属性に依存しない。</summary>
    [TestMethod]
    public void OnlyPresentationDependsOnOpenApi() =>
        Check(Types().That().Are(Outside(Presentation)).Should().NotDependOnAny(Inside(OpenApiAnnotations)));

    /// <summary>Shared は、.NET の標準ライブラリと Shared 自身だけに依存する。</summary>
    [TestMethod]
    public void SharedDependsOnlyOnStandardLibraryAndItself() =>
        Check(TypesIn(Shared).Should().NotDependOnAny(Outside(StandardLibrary, Shared)));

    /// <summary>Shared の Adapter のインターフェイスを実装するクラスは、各層の Adapter の名前空間に置く。</summary>
    [TestMethod]
    public void AdapterImplementationsResideInAdapterNamespace() =>
        Check(Classes().That().ImplementInterface(typeof(IAdapter<,>))
            .Should().ResideInNamespaceMatching(@"^Fullness\.Expense\.\w+\.Adapter$"));

    /// <summary>
    /// ExpenseClaim のコンストラクタを呼び出すのは、ExpenseClaim と ExpenseClaimFactory だけである。
    /// </summary>
    [TestMethod]
    public void OnlyFactoryCreatesExpenseClaim() =>
        Check(Types().That().AreNot(typeof(ExpenseClaim)).And().AreNot(typeof(ExpenseClaimFactory))
            .Should().NotCallAny(
                MethodMembers().That().AreConstructors().And().AreDeclaredIn(typeof(ExpenseClaim))));

    /// <summary>規則への違反がないことを確かめる。違反がある場合は、違反の内容を示して失敗する。</summary>
    private static void Check(IArchRule rule)
    {
        var violations = rule.Evaluate(Architecture).Where(result => !result.Passed)
            .Select(result => result.Description);
        Assert.AreEqual("", string.Join(Environment.NewLine, violations), rule.Description);
    }

    /// <summary>検証の対象とする、名前空間の中の型</summary>
    private static GivenTypesConjunction TypesIn(string name) =>
        Types().That().ResideInNamespaceMatching(PatternOf(name));

    /// <summary>名前空間のいずれかの中の型。外部のライブラリの型を含む。</summary>
    private static IObjectProvider<IType> Inside(params string[] names) =>
        Types(true).That().ResideInNamespaceMatching(PatternOf(names));

    /// <summary>名前空間のいずれの中にもない型。外部のライブラリの型を含む。</summary>
    private static IObjectProvider<IType> Outside(params string[] names) =>
        Types(true).That().DoNotResideInNamespaceMatching(PatternOf(names));

    /// <summary>名前空間と、その下の名前空間に一致する正規表現</summary>
    private static string PatternOf(params string[] names) =>
        $@"^({string.Join("|", names.Select(Regex.Escape))})(\.|$)";
}
