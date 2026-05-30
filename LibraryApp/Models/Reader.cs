namespace LibraryApp.Models;

public class Reader
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string LibraryCardNumber { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string RegistrationDate { get; set; } = "";
    public bool IsActive { get; set; } = true;
}