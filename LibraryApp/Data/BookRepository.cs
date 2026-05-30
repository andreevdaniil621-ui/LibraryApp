using Microsoft.Data.Sqlite;
using LibraryApp.Models;

namespace LibraryApp.Data;

public class BookRepository
{
    public List<Book> GetAll(string search = "")
    {
        var list = new List<Book>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        var sql = @"
            SELECT b.Id, b.Title, b.Isbn, b.YearPublished, b.Quantity, b.AvailableQuantity,
                   g.Name AS GenreName, p.Name AS PublisherName,
                   GROUP_CONCAT(a.FullName, ', ') AS AuthorsDisplay
            FROM Books b
            LEFT JOIN Genres g ON b.GenreId = g.Id
            LEFT JOIN Publishers p ON b.PublisherId = p.Id
            LEFT JOIN BookAuthors ba ON b.Id = ba.BookId
            LEFT JOIN Authors a ON ba.AuthorId = a.Id
            WHERE @search = '' OR b.Title LIKE '%' || @search || '%' OR a.FullName LIKE '%' || @search || '%'
            GROUP BY b.Id
            ORDER BY b.Title";
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("@search", search);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Isbn = reader.GetString(2),
                YearPublished = reader.GetInt32(3),
                Quantity = reader.GetInt32(4),
                AvailableQuantity = reader.GetInt32(5),
                GenreName = reader.GetString(6),
                PublisherName = reader.GetString(7),
                AuthorsDisplay = reader.GetString(8)
            });
        }
        return list;
    }

    public Book GetById(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        var sql = @"
            SELECT b.Id, b.Title, b.Isbn, b.YearPublished, b.Quantity, b.AvailableQuantity,
                   b.GenreId, b.PublisherId
            FROM Books b WHERE b.Id = $id";
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        return new Book
        {
            Id = reader.GetInt32(0),
            Title = reader.GetString(1),
            Isbn = reader.GetString(2),
            YearPublished = reader.GetInt32(3),
            Quantity = reader.GetInt32(4),
            AvailableQuantity = reader.GetInt32(5)
        };
    }

    public void Add(Book book, List<int> authorIds)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Books (Title, Isbn, YearPublished, Quantity, AvailableQuantity, GenreId, PublisherId)
            VALUES ($title, $isbn, $year, $quantity, $available, $genreId, $publisherId);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$title", book.Title);
        cmd.Parameters.AddWithValue("$isbn", book.Isbn);
        cmd.Parameters.AddWithValue("$year", book.YearPublished);
        cmd.Parameters.AddWithValue("$quantity", book.Quantity);
        cmd.Parameters.AddWithValue("$available", book.Quantity);
        cmd.Parameters.AddWithValue("$genreId", (object)book.GenreId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$publisherId", (object)book.PublisherId ?? DBNull.Value);
        var bookId = Convert.ToInt32(cmd.ExecuteScalar());

        foreach (var authorId in authorIds)
        {
            cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO BookAuthors (BookId, AuthorId) VALUES ($bookId, $authorId)";
            cmd.Parameters.AddWithValue("$bookId", bookId);
            cmd.Parameters.AddWithValue("$authorId", authorId);
            cmd.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void Update(Book book, List<int> authorIds)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            UPDATE Books SET Title = $title, Isbn = $isbn, YearPublished = $year,
                Quantity = $quantity, AvailableQuantity = $available,
                GenreId = $genreId, PublisherId = $publisherId
            WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", book.Id);
        cmd.Parameters.AddWithValue("$title", book.Title);
        cmd.Parameters.AddWithValue("$isbn", book.Isbn);
        cmd.Parameters.AddWithValue("$year", book.YearPublished);
        cmd.Parameters.AddWithValue("$quantity", book.Quantity);
        cmd.Parameters.AddWithValue("$available", book.AvailableQuantity);
        cmd.Parameters.AddWithValue("$genreId", (object)book.GenreId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$publisherId", (object)book.PublisherId ?? DBNull.Value);
        cmd.ExecuteNonQuery();

        cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM BookAuthors WHERE BookId = $id";
        cmd.Parameters.AddWithValue("$id", book.Id);
        cmd.ExecuteNonQuery();

        foreach (var authorId in authorIds)
        {
            cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO BookAuthors (BookId, AuthorId) VALUES ($bookId, $authorId)";
            cmd.Parameters.AddWithValue("$bookId", book.Id);
            cmd.Parameters.AddWithValue("$authorId", authorId);
            cmd.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void Delete(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Books WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    public bool IsbnExists(string isbn, int excludeId = 0)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Books WHERE Isbn = $isbn AND Id != $excludeId";
        command.Parameters.AddWithValue("$isbn", isbn);
        command.Parameters.AddWithValue("$excludeId", excludeId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }


        public int GetTotalCount()
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Books";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int GetAvailableCount()
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT SUM(AvailableQuantity) FROM Books";
        var result = cmd.ExecuteScalar();
        return result == DBNull.Value ? 0 : Convert.ToInt32(result);
    }

    public void UpdateQuantity(int bookId, int delta)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Books SET AvailableQuantity = AvailableQuantity + $delta WHERE Id = $id";
        cmd.Parameters.AddWithValue("$delta", delta);
        cmd.Parameters.AddWithValue("$id", bookId);
        cmd.ExecuteNonQuery();
    }
}