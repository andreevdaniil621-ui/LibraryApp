using Microsoft.Data.Sqlite;
using LibraryApp.Models;

namespace LibraryApp.Data;

public class FineRepository
{
    public List<Fine> GetAll(string search = "")
    {
        var list = new List<Fine>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT f.Id, f.LoanId, b.Title || ' - ' || r.FullName, f.Amount, f.IsPaid, f.PaymentDate
            FROM Fines f
            JOIN Loans l ON l.Id = f.LoanId
            JOIN Books b ON b.Id = l.BookId
            JOIN Readers r ON r.Id = l.ReaderId
            WHERE @search = '' OR b.Title LIKE '%' || @search || '%' OR r.FullName LIKE '%' || @search || '%'
            ORDER BY f.Id DESC";
        command.Parameters.AddWithValue("@search", search);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Fine
            {
                Id = reader.GetInt32(0),
                LoanId = reader.GetInt32(1),
                LoanInfo = reader.GetString(2),
                Amount = reader.GetDecimal(3),
                IsPaid = reader.GetInt32(4) == 1,
                PaymentDate = reader.IsDBNull(5) ? "" : reader.GetString(5)
            });
        }
        return list;
    }

    public void Add(Fine fine)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Fines (LoanId, Amount, IsPaid, PaymentDate)
            VALUES ($loanId, $amount, $isPaid, $paymentDate)";
        command.Parameters.AddWithValue("$loanId", fine.LoanId);
        command.Parameters.AddWithValue("$amount", fine.Amount);
        command.Parameters.AddWithValue("$isPaid", fine.IsPaid ? 1 : 0);
        command.Parameters.AddWithValue("$paymentDate", string.IsNullOrEmpty(fine.PaymentDate) ? null : fine.PaymentDate);
        command.ExecuteNonQuery();
    }

    public void Update(Fine fine)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Fines SET Amount = $amount, IsPaid = $isPaid, PaymentDate = $paymentDate
            WHERE Id = $id";
        command.Parameters.AddWithValue("$id", fine.Id);
        command.Parameters.AddWithValue("$amount", fine.Amount);
        command.Parameters.AddWithValue("$isPaid", fine.IsPaid ? 1 : 0);
        command.Parameters.AddWithValue("$paymentDate", string.IsNullOrEmpty(fine.PaymentDate) ? null : fine.PaymentDate);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Fines WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}