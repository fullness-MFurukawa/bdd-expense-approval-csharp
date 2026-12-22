using Fullness.Expense.Host.Config;
using Fullness.Expense.Infrastructure.Initializer;
using Fullness.Expense.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDomainFactories();
builder.Services.AddDomainServices();
builder.Services.AddInfrastructure();
builder.Services.AddApplication();
builder.Services.AddClock();

var app = builder.Build();

// 表を作成し、サンプルの社員を登録する（CS-041）
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ExpenseDbContext>().Database.EnsureCreated();
    scope.ServiceProvider.GetRequiredService<SampleEmployeeLoader>().Load();
}

app.Run();
