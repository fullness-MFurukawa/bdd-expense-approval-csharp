using Fullness.Expense.Domain.Exceptions;
using Fullness.Expense.Domain.Model;

namespace Fullness.Expense.Domain.Service;

/// <summary>
/// 申請の検証。申請と再申請の内容を、定められた順序で検証する。
/// </summary>
/// <remarks>
/// 検証の順序は、(1) 金額の下限、(2) 発生日が未来の日付、(3) 申請期限、(4) 領収書 とし、
/// 最初に該当したものだけを通知する（要件定義「6. 制約と前提」）。
/// </remarks>
[DomainService]
public class SubmissionPolicy
{
    /// <summary>金額の下限（REQ-1-E1）</summary>
    private static readonly Money MinimumAmount = new(1);

    /// <summary>申請期限の日数。発生日の翌日を1日目と数え、この日数の日まで受け付ける（REQ-1-E3）</summary>
    private const int DeadlineDays = 30;

    /// <summary>領収書がなくても受け付ける基準額（REQ-1-E2）</summary>
    private static readonly Money ReceiptExemptLimit = new(5_000);

    /// <summary>
    /// 申請の内容を検証する（REQ-1-E1 から REQ-1-E4）。
    /// </summary>
    /// <remarks>
    /// 経費申請の単体テストでテストダブルに替えるため、virtual とする（CS-024）。
    /// </remarks>
    /// <param name="amount">金額</param>
    /// <param name="incurredOn">発生日</param>
    /// <param name="receiptAttached">領収書の有無</param>
    /// <param name="submittedOn">申請日</param>
    /// <exception cref="ClaimRejectedException">申請を受け付けない場合</exception>
    public virtual void Validate(Money amount, DateOnly incurredOn, bool receiptAttached, DateOnly submittedOn)
    {
        if (MinimumAmount.IsGreaterThan(amount))
        {
            throw new ClaimRejectedException(RejectionReason.AmountBelowMinimum);
        }

        if (incurredOn > submittedOn)
        {
            throw new ClaimRejectedException(RejectionReason.IncurredDateInFuture);
        }

        if (submittedOn > incurredOn.AddDays(DeadlineDays))
        {
            throw new ClaimRejectedException(RejectionReason.DeadlinePassed);
        }

        if (amount.IsGreaterThan(ReceiptExemptLimit) && !receiptAttached)
        {
            throw new ClaimRejectedException(RejectionReason.ReceiptRequired);
        }
    }
}
