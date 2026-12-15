using System.ComponentModel.DataAnnotations;

namespace ApiGateway.Contracts;

public class SubmitWorkRequest
{
    [Required]
    public string StudentName { get; set; } = string.Empty;

    [Required]
    public string AssignmentId { get; set; } = string.Empty;

    [Required]
    public IFormFile File { get; set; } = null!;
}
