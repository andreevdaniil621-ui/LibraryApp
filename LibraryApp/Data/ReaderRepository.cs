using Microsoft.Data.Sqlite;
using LibraryApp.Models;

namespace LibraryApp.Data;

public class ReaderRepository
{
    public List<Reader> GetAll(string search = "")
    {
        var list = new List<Reader>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT Id, FullName, LibraryCardNumber, Phone, Email, RegistrationDate, IsActive
            FROM Readers
            WHERE @search = '' OR FullName LIKE '%' || @search || '%' OR LibraryCardNumber LIKE '%' || @search || '%'
            ORDER BY FullName";
        command.Parameters.AddWithValue("@search", search);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Reader
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                LibraryCardNumber = reader.GetString(2),
                Phone = reader.GetString(3),
                Email = reader.GetString(4),
                RegistrationDate = reader.GetString(5),
                IsActive = reader.GetInt32(6) == 1
            });
        }
        return list;
    }

    public Reader GetById(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, FullName, LibraryCardNumber, Phone, Email, RegistrationDate, IsActive FROM Readers WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        return new Reader
        {
            Id = reader.GetInt32(0),
            FullName = reader.GetString(1),
            LibraryCardNumber = reader.GetString(2),
            Phone = reader.GetString(3),
            Email = reader.GetString(4),
            RegistrationDate = reader.GetString(5),
            IsActive = reader.GetInt32(6) == 1
        };
    }

    public void Add(Reader reader)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Readers (FullName, LibraryCardNumber, Phone, Email, RegistrationDate, IsActive)
            VALUES ($fullName, $card, $phone, $email, $regDate, $isActive)";
        FillParams(command, reader);
        command.ExecuteNonQuery();
    }

    public void Update(Reader reader)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Readers SET FullName = $fullName, LibraryCardNumber = $card, Phone = $phone, Email = $email, IsActive = $isActive
            WHERE Id = $id";
        command.Parameters.AddWithValue("$id", reader.Id);
        FillParams(command, reader);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Readers WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    private void FillParams(SqliteCommand cmd, Reader r)
    {
        cmd.Parameters.AddWithValue("$fullName", r.FullName);
        cmd.Parameters.AddWithValue("$card", r.LibraryCardNumber);
        cmd.Parameters.AddWithValue("$phone", r.Phone);
        cmd.Parameters.AddWithValue("$email", r.Email);
        cmd.Parameters.AddWithValue("$regDate", r.RegistrationDate);
        cmd.Parameters.AddWithValue("$isActive", r.IsActive ? 1 : 0);
    }

    public bool CardNumberExists(string cardNumber, int excludeId = 0)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Readers WHERE LibraryCardNumber = $card AND Id != $excludeId";
        command.Parameters.AddWithValue("$card", cardNumber);
        command.Parameters.AddWithValue("$excludeId", excludeId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
    public bool HasActiveLoans(int readerId)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Loans WHERE ReaderId = $id AND Status = 'Выдана'";
        cmd.Parameters.AddWithValue("$id", readerId);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

}