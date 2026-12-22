using Fullness.Expense.Presentation.Adapter;
using Fullness.Expense.Presentation.Controller;
using Fullness.Expense.Presentation.Handler;
using Microsoft.OpenApi;

namespace Fullness.Expense.Host.Config;

/// <summary>
/// プレゼンテーション層のクラスを、依存性の注入に登録する（presentation.md「依存性の注入と起動」）。
/// </summary>
public static class PresentationConfiguration
{
    /// <summary>
    /// Adapter、コントローラ、失敗の応答、OpenAPI の仕様を登録する。
    /// </summary>
    /// <param name="services">登録先</param>
    /// <returns>登録先</returns>
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddSingleton<ClaimContentRequestAdapter>();
        services.AddSingleton<ExpenseClaimResponseAdapter>();

        services.AddControllers()
            // JSON の項目の名前は、大文字と小文字を区別する（CS-058）
            .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNameCaseInsensitive = false)
            .ConfigureApiBehaviorOptions(
                options => options.InvalidModelStateResponseFactory = InvalidRequestHandler.Handle);

        // ASP.NET Core が作成する Problem Details から、type と traceId を除く（CS-060）
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            context.ProblemDetails.Type = null;
            context.ProblemDetails.Extensions.Remove("traceId");
        });
        services.AddExceptionHandler<ApiExceptionHandler>();

        // 仕様の名前は、公開するパス（/v3/api-docs）の一部になる（CS-056）
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v3", new OpenApiInfo { Title = "申請 API", Version = "0.0.1" });
            options.EnableAnnotations();
            options.SupportNonNullableReferenceTypes();
            options.OperationFilter<ExpenseClaimApiFilter>();
            options.SchemaFilter<ExpenseClaimApiFilter>();
        });

        return services;
    }
}
