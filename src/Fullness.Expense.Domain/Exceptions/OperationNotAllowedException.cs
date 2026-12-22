namespace Fullness.Expense.Domain.Exceptions;

/// <summary>
/// 操作を受け付けない。操作そのものが許可されない（次の承認者でない、状態が異なる、申請者本人でない）。
/// </summary>
/// <remarks>
/// 業務上の文面は保持しない。<see cref="Exception.Message"/> は .NET の既定の文面であり、通知には使用しない。
/// </remarks>
public class OperationNotAllowedException : Exception;
