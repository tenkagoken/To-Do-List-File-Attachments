using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TodoAttachmentTask.Models;

public class TodoForm
{
    [Required(ErrorMessage = "Enter a task name."), StringLength(120)]
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Enter a description."), StringLength(1000)]
    public string Description { get; set; } = string.Empty;
    [Required(ErrorMessage = "Choose a deadline."), DataType(DataType.DateTime)]
    public DateTime? Deadline { get; set; }
    public IFormFile? Attachment { get; set; }
    public string? ExistingFileName { get; set; }
}
