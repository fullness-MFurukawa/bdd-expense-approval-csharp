using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;
using Fullness.Expense.Steps.Unit;
using Reqnroll;

namespace Fullness.Expense.Domain.Service;

/// <summary>
/// SubmissionPolicy の単体テストのステップ定義（features/domain/service/SubmissionPolicy.feature）。
/// </summary>
/// <remarks>
/// 業務の規則は記述しない。SubmissionPolicy の呼び出しだけを行う。
/// 受け付けなかった場合の例外は UnitScenarioContext に設定し、共通ステップ（Steps.Unit）で検証する。
/// </remarks>
[Binding]
public class SubmissionPolicyTestSteps(UnitScenarioContext context)
{
    /// <summary>申請の検証</summary>
    private readonly SubmissionPolicy _submissionPolicy = new();

    /// <summary>申請日</summary>
    private DateOnly _submittedOn;

    [Given("申請日は {日付} である")]
    public void SubmissionDateIs(DateOnly submittedOn)
    {
        _submittedOn = submittedOn;
    }

    [When("発生日 {日付}、金額 {金額}、領収書 {領収書} の申請を検証する")]
    public void ValidatesSubmission(DateOnly incurredOn, Money amount, bool receiptAttached)
    {
        try
        {
            _submissionPolicy.Validate(amount, incurredOn, receiptAttached, _submittedOn);
        }
        catch (ClaimRejectedException e)
        {
            context.ClaimRejected = e;
        }
    }
}
