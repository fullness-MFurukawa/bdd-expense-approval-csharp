using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Domain.Repository;

/// <summary>
/// 社員のリポジトリ。実装はインフラストラクチャ層に置く。
/// </summary>
public interface IEmployeeRepository
{
    /// <summary>
    /// 社員を保存する。サンプルの社員と、テストの社員の登録に使用する。
    /// </summary>
    /// <param name="employee">社員</param>
    void Save(Employee employee);

    /// <summary>
    /// 識別子で社員を取得する。
    /// </summary>
    /// <param name="id">社員の識別子</param>
    /// <returns>社員。存在しない場合は null</returns>
    Employee? FindById(EmployeeId id);
}
