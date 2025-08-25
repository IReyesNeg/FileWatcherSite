using Microsoft.Data.SqlClient;
using FileWatcherWebsite.Models;
public class EmailLogRepository
{
    private readonly string _connString;

    public EmailLogRepository(IConfiguration config)
    {
        _connString = config.GetConnectionString("DefaultConnection")!;
    }

    // READ FUNCTION
    public async Task<List<EmailLog>> GetLogsAsync()
    {
        var items = new List<EmailLog>();

        await using var conn = new SqlConnection(_connString);
        await conn.OpenAsync();

        const string sql = @"
            SELECT Id, FileName, RecipientEmail, FilesDetectedCount, FolderPath, SentAt
            FROM dbo.EmailLog
            ORDER BY SentAt DESC;";

        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            items.Add(new EmailLog
            {
                Id = reader.GetInt32(0),
                FileName = reader.GetString(1),
                RecipientEmail = reader.GetString(2),
                FilesDetectedCount = reader.GetInt32(3),
                FolderPath = reader.GetString(4),
                SentAt = reader.GetDateTime(5)
            });
        }

        return items;
    }

    //DELETE FUNCTION
    public async Task DeleteLogAsync(int id)
    {
        await using var conn = new SqlConnection(_connString);
        await conn.OpenAsync();

        const string sql = @"DELETE FROM dbo.EmailLog WHERE Id = @Id;";

        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);

        await cmd.ExecuteNonQueryAsync();
    }

}

