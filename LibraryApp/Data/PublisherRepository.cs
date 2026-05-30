using Microsoft.Data.Sqlite;
using LibraryApp.Models;

namespace LibraryApp.Data;

public class PublisherRepository
{
    public List<Publisher> GetAll()
    {
        var list = new List<Publisher>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name FROM Publishers ORDER BY Name";
        using var reader = command.ExecuteReader();
        while (reader.Read())
            list.Add(new Publisher { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        return list;
    }

    public void Add(Publisher publisher)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Publishers (Name) VALUES ($name)";
        command.Parameters.AddWithValue("$name", publisher.Name);
        command.ExecuteNonQuery();
    }

    public void Update(Publisher publisher)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Publishers SET Name = $name WHERE Id = $id";
        command.Parameters.AddWithValue("$id", publisher.Id);
        command.Parameters.AddWithValue("$name", publisher.Name);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Publishers WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}