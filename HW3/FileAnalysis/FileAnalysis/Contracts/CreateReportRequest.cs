using System.ComponentModel.DataAnnotations;

namespace FileAnalysis.Contracts;

public class CreateReportRequest
{
    // Может быть null, чтобы [Required] мог отслеживать отсутсвие чего-либо
    // Пустой Guid по дефолту Guid.Empty
    [Required]
    public Guid? ArtifactId { get; set; }

    [Required]
    public string StudentName { get; set; } = string.Empty;

    [Required]
    public string AssignmentId { get; set; } = string.Empty;
}
