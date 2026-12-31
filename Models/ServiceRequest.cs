using System.ComponentModel.DataAnnotations;
namespace Relaudesk.Models;
public class ServiceRequest
{
    public int Id { get; set; }
    [Required, StringLength(120, MinimumLength = 4)] public string Title { get; set; } = "";
    [Required, StringLength(4000, MinimumLength = 10)] public string Description { get; set; } = "";
    [Required, StringLength(50)] public string Category { get; set; } = "General";
    public RequestPriority Priority { get; set; } = RequestPriority.Normal;
    public RequestStatus Status { get; set; } = RequestStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    [Required] public string CreatedById { get; set; } = "";
    public ApplicationUser? CreatedBy { get; set; }
    public string? AssignedToId { get; set; }
    public ApplicationUser? AssignedTo { get; set; }
    public ICollection<RequestComment> Comments { get; set; } = new List<RequestComment>();
}