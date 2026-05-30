using Microsoft.Data.Sqlite;
using LibraryApp.Models;

namespace LibraryApp.Data;

public class LoanRepository
{
    public List<Loan> GetAll(string search = "")
    {
        var list = new List<Loan>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT l.Id, l.BookId, b.Title, l.ReaderId, r.FullName, l.LoanDate, l.DueDate, l.ReturnDate, l.Status
            FROM Loans l
            JOIN Books b ON b.Id = l.BookId
            JOIN Readers r ON r.Id = l.ReaderId
            WHERE @search = '' OR b.Title LIKE '%' || @search || '%' OR r.FullName LIKE '%' || @search || '%'
            ORDER BY l.LoanDate DESC";
        command.Parameters.AddWithValue("@search", search);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Loan
            {
                Id = reader.GetInt32(0),
                BookId = reader.GetInt32(1),
                BookTitle = reader.GetString(2),
                ReaderId = reader.GetInt32(3),
                ReaderName = reader.GetString(4),
                LoanDate = reader.GetString(5),
                DueDate = reader.GetString(6),
                ReturnDate = reader.IsDBNull(7) ? "" : reader.GetString(7),
                Status = reader.GetString(8)
            });
        }
        return list;
    }

    public Loan GetById(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT l.Id, l.BookId, b.Title, l.ReaderId, r.FullName, l.LoanDate, l.DueDate, l.ReturnDate, l.Status
            FROM Loans l
            JOIN Books b ON b.Id = l.BookId
            JOIN Readers r ON r.Id = l.ReaderId
            WHERE l.Id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        return new Loan
        {
            Id = reader.GetInt32(0),
            BookId = reader.GetInt32(1),
            BookTitle = reader.GetString(2),
            ReaderId = reader.GetInt32(3),
            ReaderName = reader.GetString(4),
            LoanDate = reader.GetString(5),
            DueDate = reader.GetString(6),
            ReturnDate = reader.IsDBNull(7) ? "" : reader.GetString(7),
            Status = reader.GetString(8)
        };
    }

    public void Add(Loan loan)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Loans (BookId, ReaderId, LoanDate, DueDate, Status)
            VALUES ($bookId, $readerId, $loanDate, $dueDate, $status)";
        command.Parameters.AddWithValue("$bookId", loan.BookId);
        command.Parameters.AddWithValue("$readerId", loan.ReaderId);
        command.Parameters.AddWithValue("$loanDate", loan.LoanDate);
        command.Parameters.AddWithValue("$dueDate", loan.DueDate);
        command.Parameters.AddWithValue("$status", loan.Status);
        command.ExecuteNonQuery();
    }

    public void Update(Loan loan)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Loans SET BookId = $bookId, ReaderId = $readerId, LoanDate = $loanDate,
                DueDate = $dueDate, ReturnDate = $returnDate, Status = $status
            WHERE Id = $id";
        command.Parameters.AddWithValue("$id", loan.Id);
        command.Parameters.AddWithValue("$bookId", loan.BookId);
        command.Parameters.AddWithValue("$readerId", loan.ReaderId);
        command.Parameters.AddWithValue("$loanDate", loan.LoanDate);
        command.Parameters.AddWithValue("$dueDate", loan.DueDate);
        command.Parameters.AddWithValue("$returnDate", string.IsNullOrEmpty(loan.ReturnDate) ? null : loan.ReturnDate);
        command.Parameters.AddWithValue("$status", loan.Status);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Loans WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    public int GetActiveLoansCount()
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Loans WHERE Status = 'Выдана'";
        return Convert.ToInt32(command.ExecuteScalar());
    }
}