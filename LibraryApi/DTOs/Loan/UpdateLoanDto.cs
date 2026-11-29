namespace LibraryApi.DTOs.Loan;

            public class UpdateLoanDto
            {
    public int Id { get; set; }
                public int BookId { get; set; }
public int BorrowerId { get; set; }
public DateTime LoanDate { get; set; }
public DateTime? ReturnDate { get; set; }
            }
