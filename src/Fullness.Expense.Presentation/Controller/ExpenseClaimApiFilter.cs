using Fullness.Expense.Presentation.Request;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Fullness.Expense.Presentation.Controller;

/// <summary>
/// OpenAPI の属性で記述できない説明を、申請 API の仕様に加える（presentation.md「5. OpenAPI」、CS-055）。
/// </summary>
/// <remarks>
/// 操作には、申請する操作の Location ヘッダーと、操作する社員の識別子の例（サンプルの社員）を加える。
/// 要求の本文には、金額と摘要の例を加える。
/// </remarks>
public class ExpenseClaimApiFilter : IOperationFilter, ISchemaFilter
{
    /// <summary>操作の識別子と、操作する社員の識別子の例の対応</summary>
    private static readonly Dictionary<string, string> EmployeeIdExamples = new()
    {
        ["submit"] = "E001",
        ["approve"] = "E002",
        ["sendBack"] = "E002",
        ["resubmit"] = "E001",
        ["withdraw"] = "E001",
        ["settle"] = "E004",
    };

    /// <inheritdoc/>
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Responses?.GetValueOrDefault("201") is OpenApiResponse created)
        {
            created.Headers = new Dictionary<string, IOpenApiHeader>
            {
                ["Location"] = new OpenApiHeader
                {
                    Description = "登録した経費申請の URI",
                    Schema = new OpenApiSchema { Type = JsonSchemaType.String },
                },
            };
        }

        var employeeId = operation.Parameters?.OfType<OpenApiParameter>()
            .SingleOrDefault(parameter => parameter.In == ParameterLocation.Header);
        if (employeeId is not null)
        {
            employeeId.Example = EmployeeIdExamples[operation.OperationId!];
        }
    }

    /// <inheritdoc/>
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        // 本文を参照する箇所でも呼ばれる。参照は項目を持たないため、対象としない
        if (context.Type != typeof(ClaimContentRequest) || schema is not OpenApiSchema { Properties: { } properties })
        {
            return;
        }

        ((OpenApiSchema)properties["amount"]).Examples = [3000];
        ((OpenApiSchema)properties["description"]).Examples = ["顧客訪問の交通費"];
    }
}
