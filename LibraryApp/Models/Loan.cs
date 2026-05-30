namespace LibraryApp.Models;

public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = "";
    public int ReaderId { get; set; }
    public string ReaderName { get; set; } = "";
    public string LoanDate { get; set; } = "";
    public string DueDate { get; set; } = "";
    public string ReturnDate { get; set; } = "";
    public string Status { get; set; } = "Выдана";
}