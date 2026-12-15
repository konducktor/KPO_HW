namespace FileStoring.Models;

public class Artifact
{
    // Guid генерируется в коде ещё до записи в БД,
    // поэтому им сразу можно назвать файл на диске.
    public Guid Id { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public string AssignmentId { get; set; } = string.Empty;

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public long SizeInBytes { get; set; }

    // Npgsql требует DateTimeKind.Utc для колонок timestamptz
    public DateTime UploadedAtUtc { get; set; }
}
