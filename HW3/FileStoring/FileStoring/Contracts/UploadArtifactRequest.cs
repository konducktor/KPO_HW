using System.ComponentModel.DataAnnotations;

namespace FileStoring.Contracts;

public class UploadArtifactRequest
{
    [Required]
    public string StudentName { get; set; } = string.Empty;

    [Required]
    public string AssignmentId { get; set; } = string.Empty;

    [Required]
    public IFormFile File { get; set; } = null!;
}
