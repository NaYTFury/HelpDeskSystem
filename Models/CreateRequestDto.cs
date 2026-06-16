using System.ComponentModel.DataAnnotations;

namespace HelpDeskSystem.Models;

public class CreateRequestDto
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string AuthorName { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Priority { get; set; } = string.Empty;
}
