using Microsoft.Data.Sqlite;
using LibraryApp.Models;

namespace LibraryApp.Data;

public class AuthorRepository
{
    public List<Author> GetAll()
    {
        var list = new List<Author>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, FullName FROM Authors ORDER BY FullName";
        using var reader = command.ExecuteReader();
        while (reader.Read())
            list.Add(new Author { Id = reader.GetInt32(0), FullName = reader.GetString(1) });
        return list;
    }

    public Author GetById(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, FullName FROM Authors WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        return new Author { Id = reader.GetInt32(0), FullName = reader.GetString(1) };
    }

    public void Add(Author author)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Authors (FullName) VALUES ($name)";
        command.Parameters.AddWithValue("$name", author.FullName);
        command.ExecuteNonQuery();
    }

    public void Update(Author author)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Authors SET FullName = $name WHERE Id = $id";
        command.Parameters.AddWithValue("$id", author.Id);
        command.Parameters.AddWithValue("$name", author.FullName);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Authors WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}