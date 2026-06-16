using System.ComponentModel.DataAnnotations;

namespace HelpDeskSystem.Models;

public class UpdateStatusDto
{
    [Required]
    public RequestStatus Status { get; set; }
}
