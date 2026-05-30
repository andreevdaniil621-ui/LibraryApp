namespace LibraryApp.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Isbn { get; set; } = "";
    public int YearPublished { get; set; }
    public int Quantity { get; set; }
    public int AvailableQuantity { get; set; }
    public string GenreName { get; set; } = "";
    public string PublisherName { get; set; } = "";
    public string AuthorsDisplay { get; set; } = "";
    public int? GenreId { get; set; }
    public int? PublisherId { get; set; }
}