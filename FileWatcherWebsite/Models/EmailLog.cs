namespace FileWatcherWebsite.Models
{
    public class EmailLog
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string RecipientEmail { get; set; } = string.Empty;
        public int FilesDetectedCount { get; set; }
        public string FolderPath { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }
    }
}