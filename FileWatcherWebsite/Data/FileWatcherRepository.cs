using FileWatcherWebsite.Models;
using Microsoft.Data.SqlClient;

namespace FileWatcherWebsite.Data
{
    public class FileWatcherRepository
    {
        private readonly string _connString;

        public FileWatcherRepository(IConfiguration config)
        {
            _connString = config.GetConnectionString("DefaultConnection")!;
        }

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
                var log = new EmailLog
                {
                    Id = reader.GetInt32(0),
                    FileName = reader.GetString(1),
                    RecipientEmail = reader.GetString(2),
                    FilesDetectedCount = reader.GetInt32(3),
                    FolderPath = reader.GetString(4),
                    SentAt = reader.GetDateTime(5)
                };
                items.Add(log);
            }

            return items;
        }
    }
}
