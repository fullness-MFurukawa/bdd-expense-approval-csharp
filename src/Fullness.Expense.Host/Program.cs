using Fullness.Expense.Host.Config;
using Fullness.Expense.Infrastructure.Initializer;
using Fullness.Expense.Infrastructure.Repository;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDomainFactories();
builder.Services.AddDomainServices();
builder.Services.AddInfrastructure();
builder.Services.AddApplication();
builder.Services.AddClock();
builder.Services.AddPresentation();

var app = builder.Build();

// 表を作成し、サンプルの社員を登録する（CS-041）
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ExpenseDbContext>().Database.EnsureCreated();
    scope.ServiceProvider.GetRequiredService<SampleEmployeeLoader>().Load();
}

// 失敗の応答を、Problem Details に変換する（CS-060）
app.UseExceptionHandler();
app.UseStatusCodePages();

// OpenAPI の仕様と Swagger UI を公開する。パスは Java 版と同じとする（CS-056）
app.UseSwagger(options =>
{
    options.RouteTemplate = "{documentName}/api-docs";
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
});
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "swagger-ui";
    options.SwaggerEndpoint("/v3/api-docs", "申請 API");
});
app.MapGet("/swagger-ui.html", () => Results.Redirect("/swagger-ui/index.html")).ExcludeFromDescription();

app.MapControllers();

app.Run();
