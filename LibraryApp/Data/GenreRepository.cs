using Microsoft.Data.Sqlite;
using LibraryApp.Models;

namespace LibraryApp.Data;

public class GenreRepository
{
    public List<Genre> GetAll()
    {
        var list = new List<Genre>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name FROM Genres ORDER BY Name";
        using var reader = command.ExecuteReader();
        while (reader.Read())
            list.Add(new Genre { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        return list;
    }

    public void Add(Genre genre)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Genres (Name) VALUES ($name)";
        command.Parameters.AddWithValue("$name", genre.Name);
        command.ExecuteNonQuery();
    }

    public void Update(Genre genre)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Genres SET Name = $name WHERE Id = $id";
        command.Parameters.AddWithValue("$id", genre.Id);
        command.Parameters.AddWithValue("$name", genre.Name);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Genres WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}