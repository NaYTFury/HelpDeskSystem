namespace HelpDeskSystem.Models;

public class Request
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string AuthorName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public RequestStatus Status { get; set; }

    public string Priority { get; set; } = string.Empty;
}
