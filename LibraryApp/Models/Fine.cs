namespace LibraryApp.Models;

public class Fine
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public string LoanInfo { get; set; } = "";
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; }
    public string PaymentDate { get; set; } = "";
}