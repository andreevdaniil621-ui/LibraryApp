using Microsoft.Data.Sqlite;
namespace LibraryApp.Data;

public static class DbConnectionFactory
{
    private const string ConnectionString = "Data Source=library.db";
    public static SqliteConnection Create() => new SqliteConnection(ConnectionString);
}