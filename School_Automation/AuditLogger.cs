using System;
using Microsoft.Data.SqlClient;

namespace School_Automation
{
    public static class AuditLogger
    {
        public static void LogAction(int userId, string actionType, string entityName, int? entityId, string details)
        {
            try
            {
                using SqlConnection con = DatabaseHelper.OpenConnection();
                using SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO dbo.AuditLogTable (UserID, ActionType, EntityName, EntityID, Details, Timestamp)
                    VALUES (@UserID, @ActionType, @EntityName, @EntityID, @Details, @Timestamp)", con);
                
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@ActionType", actionType);
                cmd.Parameters.AddWithValue("@EntityName", entityName);
                cmd.Parameters.AddWithValue("@EntityID", (object?)entityId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Details", details ?? string.Empty);
                cmd.Parameters.AddWithValue("@Timestamp", DateTime.Now);
                
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // In a production app, we would log to a file here if DB fails
                System.Diagnostics.Debug.WriteLine($"Failed to write audit log: {ex.Message}");
            }
        }
    }
}
