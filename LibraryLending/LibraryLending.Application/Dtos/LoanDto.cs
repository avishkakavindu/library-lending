namespace LibraryLending.Application.Dtos
{
    public sealed record LoanDto(
        Guid LoanId,
        Guid BookId,
        Guid MemberId,
        DateTime CheckedOutAtUtc,
        DateTime DueAtUtc,
        DateTime? ReturnedAtUtc,
        bool IsReturned
    );

    
}
