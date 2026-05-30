using Microsoft.Data.Sqlite;
using LibraryApp.Models;

namespace LibraryApp.Data;

public class ActionLogRepository
{
    public void Log(string userLogin, string actionType, string entityName, string entityId, string details)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO ActionLogs (UserLogin, ActionType, EntityName, EntityId, Details, CreatedAt)
            VALUES ($userLogin, $actionType, $entityName, $entityId, $details, $createdAt)";
        cmd.Parameters.AddWithValue("$userLogin", userLogin);
        cmd.Parameters.AddWithValue("$actionType", actionType);
        cmd.Parameters.AddWithValue("$entityName", entityName);
        cmd.Parameters.AddWithValue("$entityId", entityId);
        cmd.Parameters.AddWithValue("$details", details);
        cmd.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        cmd.ExecuteNonQuery();
    }

    public List<ActionLog> GetAll()
    {
        var list = new List<ActionLog>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, UserLogin, ActionType, EntityName, EntityId, Details, CreatedAt FROM ActionLogs ORDER BY CreatedAt DESC";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new ActionLog
            {
                Id = reader.GetInt32(0),
                UserLogin = reader.GetString(1),
                ActionType = reader.GetString(2),
                EntityName = reader.GetString(3),
                EntityId = reader.GetString(4),
                Details = reader.GetString(5),
                CreatedAt = reader.GetString(6)
            });
        }
        return list;
    }
}