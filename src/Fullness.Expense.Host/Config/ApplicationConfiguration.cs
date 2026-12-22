using Fullness.Expense.Application.Adapter;
using Fullness.Expense.Application.Interactor;
using Fullness.Expense.Application.UseCase;

namespace Fullness.Expense.Host.Config;

/// <summary>
/// アプリケーション層のクラスを、依存性の注入に登録する（application.md「依存性の注入」、CS-050）。
/// </summary>
public static class ApplicationConfiguration
{
    /// <summary>
    /// Adapter、インタラクターの共通の部品、インタラクターを登録する。インタラクターは、ユースケースのインターフェイスの型で登録する。
    /// </summary>
    /// <param name="services">登録先</param>
    /// <returns>登録先</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<ClaimContentAdapter>();
        services.AddSingleton<ExpenseClaimResultAdapter>();

        services.AddScoped<ExpenseClaimFinder>();
        services.AddScoped<OperatorFinder>();
        services.AddScoped<OperatorRoleFinder>();

        services.AddScoped<ISubmitExpenseClaimUseCase, SubmitExpenseClaimInteractor>();
        services.AddScoped<IApproveExpenseClaimUseCase, ApproveExpenseClaimInteractor>();
        services.AddScoped<ISendBackExpenseClaimUseCase, SendBackExpenseClaimInteractor>();
        services.AddScoped<IResubmitExpenseClaimUseCase, ResubmitExpenseClaimInteractor>();
        services.AddScoped<IFindExpenseClaimUseCase, FindExpenseClaimInteractor>();
        services.AddScoped<IWithdrawExpenseClaimUseCase, WithdrawExpenseClaimInteractor>();
        services.AddScoped<ISettleExpenseClaimUseCase, SettleExpenseClaimInteractor>();
        return services;
    }
}
